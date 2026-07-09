"""
Sync Azure DevOps tickets to data/2_tickets/
Sprint 134-164, User Story + Bug only
"""

import os
import requests
import base64
import re
from html import unescape
from dotenv import load_dotenv

load_dotenv()

# Parse Azure DevOps URL from .env
ORG_URL = os.getenv('AZURE_DEVOPS_ORG')  # e.g., https://ericsson-web.visualstudio.com
PROJECT = os.getenv('AZURE_DEVOPS_PROJECT')
PAT = os.getenv('AZURE_DEVOPS_PAT')

# Build base URL (supports both dev.azure.com and visualstudio.com)
BASE_URL = f"{ORG_URL}/{PROJECT}/_apis"

# Auth header
auth = base64.b64encode(f':{PAT}'.encode()).decode()
headers = {
    'Authorization': f'Basic {auth}',
    'Content-Type': 'application/json'
}

# Exclude patterns
EXCLUDE_TITLES = [
    "deployment and testing",
    "New testcases for Automation- Desktop and Mobile",
    "AT- Update the testcases for Desktop and Mobile",
    "VT- New testcases and update"
]

def query_work_items():
    """Query work items filtered by sprint 134-164 directly in WIQL"""
    url = f'{BASE_URL}/wit/wiql?api-version=7.0'

    # Filter by sprint in WIQL using UNDER operator — avoids fetching entire project
    # UNDER includes the iteration path itself and all child paths
    sprint_conditions = " OR ".join([
        f"[System.IterationPath] UNDER '{PROJECT}\\Sprint {n}'"
        for n in range(134, 165)
    ])

    wiql = {
        "query": f"""
        SELECT [System.Id]
        FROM WorkItems
        WHERE [System.TeamProject] = @project
        AND [System.WorkItemType] IN ('User Story', 'Bug')
        AND ({sprint_conditions})
        ORDER BY [System.Id] DESC
        """
    }

    response = requests.post(url, json=wiql, headers=headers)
    response.raise_for_status()

    work_items = response.json().get('workItems', [])
    return [wi['id'] for wi in work_items]

def get_work_items_batch(item_ids, batch_size=200):
    """Get work item details in batches (up to 200 per request)"""
    url = f'{BASE_URL}/wit/workitemsbatch?api-version=7.0'

    all_items = []
    total_batches = (len(item_ids) + batch_size - 1) // batch_size

    for batch_num, i in enumerate(range(0, len(item_ids), batch_size), 1):
        batch_ids = item_ids[i:i + batch_size]
        payload = {"ids": batch_ids}
        response = requests.post(url, json=payload, headers=headers)
        response.raise_for_status()
        all_items.extend(response.json().get('value', []))
        print(f"  Fetching batch {batch_num}/{total_batches} ({len(all_items)} items so far)...")

    return all_items

def get_sprint_number(item):
    """Get sprint number from work item, return None if not in range 134-164"""
    iteration = item['fields'].get('System.IterationPath', '')

    # Extract sprint number from path (e.g., "Sprint 134")
    parts = iteration.split('\\')
    for part in parts:
        if 'Sprint' in part:
            try:
                sprint_num = int(part.replace('Sprint', '').strip())
                if 134 <= sprint_num <= 164:
                    return sprint_num
            except:
                pass

    return None

def should_exclude(title):
    """Check if title contains exclude patterns"""
    title_lower = title.lower()
    return any(pattern.lower() in title_lower for pattern in EXCLUDE_TITLES)

def clean_html(text):
    """Remove HTML tags and clean text"""
    if not text or text == 'N/A':
        return text

    # Remove HTML tags
    text = re.sub(r'<[^>]+>', '', text)

    # Unescape HTML entities
    text = unescape(text)

    # Clean extra whitespace
    text = re.sub(r'\n\s*\n', '\n\n', text)
    text = text.strip()

    return text if text else 'N/A'

def save_ticket(item):
    """Save work item to .txt file"""
    fields = item['fields']

    item_id = item['id']
    title = fields.get('System.Title', 'Untitled')
    description = clean_html(fields.get('System.Description', 'N/A'))
    acceptance = clean_html(fields.get('Microsoft.VSTS.Common.AcceptanceCriteria', 'N/A'))
    technical = clean_html(fields.get('Custom.TechnicalSolution', fields.get('Microsoft.VSTS.CMMI.TechnicalSolution', 'N/A')))
    work_type = fields.get('System.WorkItemType', 'Unknown')

    # Sanitize filename
    safe_title = "".join(c if c.isalnum() or c in (' ', '-', '_') else '_' for c in title)
    filename = f"{item_id}_{safe_title[:50]}.txt"

    # Format content
    content = f"""# {work_type}: {title}

**ID:** {item_id}

## Description
{description}

## Acceptance Criteria
{acceptance}

## Technical Solution
{technical}
"""

    # Save
    output_dir = './data/2_tickets'
    os.makedirs(output_dir, exist_ok=True)

    filepath = os.path.join(output_dir, filename)
    with open(filepath, 'w', encoding='utf-8') as f:
        f.write(content)

def main():
    print("=" * 60)
    print("  Azure DevOps Ticket Sync")
    print("=" * 60)

    # Query work items — sprint 134-164 filtered in WIQL
    print("\n[STEP 1] Querying sprint 134-164 from ADO...")
    item_ids = query_work_items()
    print(f"  Found {len(item_ids)} work items in sprint 134-164")

    if not item_ids:
        print("  No work items found. Check PROJECT name and iteration path format.")
        return

    # Fetch all details in batches (200 items per request)
    print(f"\n  Fetching details in batches of 200...")
    filtered_items = get_work_items_batch(item_ids)

    # Count by sprint
    sprint_counts = {n: 0 for n in range(134, 165)}
    for item in filtered_items:
        sprint_num = get_sprint_number(item)
        if sprint_num:
            sprint_counts[sprint_num] += 1

    print(f"\n  Total work items in sprint 134-164: {len(filtered_items)}")
    print("\n  Breakdown by sprint:")
    for sprint_num in sorted(sprint_counts.keys()):
        print(f"    Sprint {sprint_num}: {sprint_counts[sprint_num]} tickets")

    print(f"\n[STEP 2] Saving tickets...")

    saved_count = 0
    sprint_saved = {n: 0 for n in range(134, 165)}

    for idx, item in enumerate(filtered_items, 1):
        item_id = item['id']
        sprint_num = get_sprint_number(item)
        print(f"  [{idx}/{len(filtered_items)}] {item_id}...", end=' ')

        try:
            # Filter by title
            title = item['fields'].get('System.Title', '')
            if should_exclude(title):
                print(f"SKIP (excluded)")
                continue

            # Save
            save_ticket(item)
            print(f"SAVED")
            saved_count += 1
            if sprint_num:
                sprint_saved[sprint_num] += 1

        except Exception as e:
            print(f"ERROR: {e}")

    print(f"\n[DONE] Saved {saved_count}/{len(filtered_items)} tickets to ./data/2_tickets/")
    print("\n  Saved by sprint (non-zero only):")
    for sprint_num in sorted(sprint_saved.keys()):
        if sprint_saved[sprint_num] > 0:
            print(f"    Sprint {sprint_num}: {sprint_saved[sprint_num]} tickets")

if __name__ == "__main__":
    main()
