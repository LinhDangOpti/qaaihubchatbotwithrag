# QA-AI-Hub — Demo Setup Guide

## Prerequisites

- Python 3.7+
- Git Bash or PowerShell
- GitHub Copilot subscription (for GPT-4o via GitHub Models API)

---

## First-time Setup (5 minutes)

```bash
# 1. Clone or copy the project folder
cd Ericsson_QA_Hub_AI

# 2. Create virtual environment
python -m venv venv
venv\Scripts\activate        # Windows
# source venv/bin/activate   # Mac/Linux

# 3. Install dependencies
pip install -r requirements.txt

# 4. Configure API keys
# Edit .env and fill in:
#   GITHUB_TOKEN=your_github_pat
#   AZURE_DEVOPS_TOKEN=your_ado_pat   (for ticket sync only)

# 5. Build knowledge base (run once, takes ~10 minutes)
python src/ingest.py

# 6. Launch the app
streamlit run app.py
```

App opens at **http://localhost:8501**

---

## Syncing Latest Data

```bash
# Sync tickets from Azure DevOps
python scripts/sync_and_embed_tickets.py

# Sync code changes (incremental — only re-embeds changed files)
python src/ingest_incremental.py
```

---

## Demo Script (10 minutes)

### 1. Code search (2 min)
> *"What does ClickTrackController do?"*

Shows: class-level semantic understanding, file path + date citation.

### 2. Code + method drilldown (2 min)
> *"What is GstSearchProvider responsible for?"*

Shows: method-level chunking, interface resolution.

### 3. Ticket lookup (2 min)
> *"What are the latest ticket requirements?"*

Shows: ADO ticket retrieval, sprint context.

### 4. Cross-source question (3 min) — **the wow moment**
> *"How is the ETR page creation process reflected in the tickets and code?"*

Shows: single query pulling from docs + tickets + code simultaneously.

---

## Knowledge Base at a Glance

| Source | Volume |
|--------|--------|
| C# source code | ~1,937 files |
| Azure DevOps tickets | ~556 tickets (Sprint 134–164) |
| Word/Excel documents | 32 files |
| **Total chunks indexed** | **~3,400+** |

---

## Troubleshooting

| Problem | Fix |
|---------|-----|
| "Failed to load knowledge base" | Run `python src/ingest.py` first |
| Slow first load | Normal — embedding model loads into memory (~20s) |
| Answer says "not found" | Try rephrasing; check sync is up to date |
| GitHub Models rate limit | Wait 1 minute; free tier has per-minute limit |
