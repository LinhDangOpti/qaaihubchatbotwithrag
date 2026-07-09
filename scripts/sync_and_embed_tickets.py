"""
Sync tickets from Azure DevOps (current sprint) + embed into ChromaDB
Run: python scripts/sync_and_embed_tickets.py
"""

import os
import requests
import base64
import re
from html import unescape
from dotenv import load_dotenv
from langchain_community.document_loaders import TextLoader
from langchain_community.embeddings import SentenceTransformerEmbeddings
from langchain_community.vectorstores import Chroma

load_dotenv()

ORG_URL  = os.getenv('AZURE_DEVOPS_ORG')
PROJECT  = os.getenv('AZURE_DEVOPS_PROJECT')
PAT      = os.getenv('AZURE_DEVOPS_PAT')

BASE_URL = f"{ORG_URL}/{PROJECT}/_apis"
auth     = base64.b64encode(f':{PAT}'.encode()).decode()
headers  = {
    'Authorization': f'Basic {auth}',
    'Content-Type': 'application/json'
}

TICKETS_DIR = './data/2_tickets'
CHROMA_DIR  = os.getenv('CHROMA_PERSIST_DIR', './chroma_db')
COLLECTION  = os.getenv('CHROMA_COLLECTION', 'qa_hub_poc')

EXCLUDE_TITLES = [
    "deployment and testing",
    "New testcases for Automation- Desktop and Mobile",
    "AT- Update the testcases for Desktop and Mobile",
    "VT- New testcases and update"
]

# 1 ticket = 1 chunk — tickets are short enough to be stored whole


# --- STEP 1: FETCH TICKETS ---

def get_default_team():
    """Get the default team name for the project"""
    # If explicitly set in .env, use it
    team_env = os.getenv('AZURE_DEVOPS_TEAM', '')
    if team_env and team_env != PROJECT:
        return team_env

    # Otherwise fetch the first team from the project
    url = f"{ORG_URL}/_apis/projects/{PROJECT}/teams?api-version=7.0"
    response = requests.get(url, headers=headers)
    response.raise_for_status()
    teams = response.json().get('value', [])
    if not teams:
        raise ValueError("No teams found in project")
    return teams[0]['name']


def get_current_iteration():
    """Get the current sprint iteration path from ADO"""
    team = get_default_team()
    print(f"  Using team: {team}")

    url = f"{ORG_URL}/{PROJECT}/{team}/_apis/work/teamsettings/iterations?$timeframe=current&api-version=7.0"
    response = requests.get(url, headers=headers)
    response.raise_for_status()

    iterations = response.json().get('value', [])
    if not iterations:
        raise ValueError("No current iteration found.")

    iteration = iterations[0]
    print(f"  Current sprint: {iteration['name']} ({iteration['path']})")
    return iteration['path'], iteration['name']


def query_work_items(iteration_path):
    """Query User Story + Bug for the current iteration"""
    url = f'{BASE_URL}/wit/wiql?api-version=7.0'
    wiql = {
        "query": f"""
        SELECT [System.Id]
        FROM WorkItems
        WHERE [System.TeamProject] = @project
        AND [System.WorkItemType] IN ('User Story', 'Bug')
        AND [System.IterationPath] UNDER '{iteration_path}'
        ORDER BY [System.Id] DESC
        """
    }
    response = requests.post(url, json=wiql, headers=headers)
    response.raise_for_status()
    return [wi['id'] for wi in response.json().get('workItems', [])]


def get_work_items_batch(item_ids, batch_size=200):
    """Get work item details in batches"""
    url = f'{BASE_URL}/wit/workitemsbatch?api-version=7.0'
    all_items = []
    for i in range(0, len(item_ids), batch_size):
        batch_ids = item_ids[i:i + batch_size]
        response = requests.post(url, json={"ids": batch_ids}, headers=headers)
        response.raise_for_status()
        all_items.extend(response.json().get('value', []))
    return all_items


def clean_html(text):
    if not text or text == 'N/A':
        return text
    text = re.sub(r'<[^>]+>', '', text)
    text = unescape(text)
    text = re.sub(r'\n\s*\n', '\n\n', text)
    return text.strip() or 'N/A'


def should_exclude(title):
    title_lower = title.lower()
    return any(p.lower() in title_lower for p in EXCLUDE_TITLES)


def save_ticket(item, sprint_name):
    """Save work item to .txt file, returns filepath"""
    fields      = item['fields']
    item_id     = item['id']
    title       = fields.get('System.Title', 'Untitled')
    description = clean_html(fields.get('System.Description', 'N/A'))
    acceptance  = clean_html(fields.get('Microsoft.VSTS.Common.AcceptanceCriteria', 'N/A'))
    technical   = clean_html(fields.get('Custom.TechnicalSolution',
                             fields.get('Microsoft.VSTS.CMMI.TechnicalSolution', 'N/A')))
    work_type   = fields.get('System.WorkItemType', 'Unknown')

    safe_title = "".join(c if c.isalnum() or c in (' ', '-', '_') else '_' for c in title)
    filename   = f"{item_id}_{safe_title[:50]}.txt"

    content = f"""# {work_type}: {title}

**ID:** {item_id}
**Sprint:** {sprint_name}

## Description
{description}

## Acceptance Criteria
{acceptance}

## Technical Solution
{technical}
"""
    os.makedirs(TICKETS_DIR, exist_ok=True)
    filepath = os.path.join(TICKETS_DIR, filename)
    with open(filepath, 'w', encoding='utf-8') as f:
        f.write(content)

    return filepath


# --- STEP 2: EMBED ---

def embed_tickets(filepaths, sprint_name):
    """Delete old chunks for this sprint, embed new ones"""
    embeddings   = SentenceTransformerEmbeddings(model_name="all-MiniLM-L6-v2")
    vectorstore  = Chroma(
        persist_directory=CHROMA_DIR,
        embedding_function=embeddings,
        collection_name=COLLECTION
    )

    # Delete old chunks for this sprint
    print(f"\n[STEP 3] Removing old chunks for sprint: {sprint_name}...")
    try:
        vectorstore._collection.delete(where={"sprint": sprint_name})
        print(f"  [DELETE] Old chunks removed")
    except Exception as e:
        print(f"  [WARN] Could not delete old chunks: {e}")

    # Load and embed new files
    print(f"\n[STEP 4] Embedding {len(filepaths)} tickets...")
    docs = []
    for filepath in filepaths:
        try:
            loader = TextLoader(filepath, encoding='utf-8')
            loaded = loader.load()
            for doc in loaded:
                doc.metadata.update({
                    'source_type': 'ticket',
                    'file_name'  : os.path.basename(filepath),
                    'file_path'  : filepath,
                    'sprint'     : sprint_name
                })
            docs.extend(loaded)
        except Exception as e:
            print(f"  [SKIP] {filepath}: {e}")

    if docs:
        vectorstore.add_documents(docs)  # 1 ticket = 1 chunk, no splitting
        print(f"  [ADD] {len(docs)} ticket chunks embedded")

    return len(docs) if docs else 0


# --- MAIN ---

def main():
    print("=" * 60)
    print("  Ticket Sync + Embed  (@CurrentIteration)")
    print("=" * 60)

    # Get current sprint
    print("\n[STEP 1] Getting current iteration from ADO...")
    iteration_path, sprint_name = get_current_iteration()

    # Query tickets
    print(f"\n[STEP 2] Fetching tickets for {sprint_name}...")
    item_ids = query_work_items(iteration_path)
    print(f"  Found {len(item_ids)} work items")

    if not item_ids:
        print("  No work items found.")
        return

    items = get_work_items_batch(item_ids)

    # Save tickets
    saved_files = []
    skipped = 0
    for item in items:
        title = item['fields'].get('System.Title', '')
        if should_exclude(title):
            skipped += 1
            continue
        filepath = save_ticket(item, sprint_name)
        saved_files.append(filepath)

    print(f"  Saved: {len(saved_files)} tickets, Skipped: {skipped}")

    # Embed
    total_embedded = embed_tickets(saved_files, sprint_name)

    print(f"\n[DONE] {len(saved_files)} tickets saved, {total_embedded} chunks embedded")
    print(f"  Sprint: {sprint_name}")


if __name__ == "__main__":
    main()
