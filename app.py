"""
STREAMLIT CHAT UI
Run: streamlit run app.py
"""

import sys, os, sqlite3
sys.path.insert(0, os.path.join(os.path.dirname(__file__), 'src'))

import streamlit as st
from dotenv import load_dotenv
from query import load_retriever, ask

load_dotenv()

ERICSSON_BLUE = "#0082F0"

st.set_page_config(
    page_title="QA-AI-Hub | Ericsson",
    page_icon="🔵",
    layout="wide"
)

st.markdown(f"""
<style>
    /* Brand header */
    .brand-header {{
        background: linear-gradient(135deg, {ERICSSON_BLUE}, #005ab3);
        padding: 1rem 1.5rem;
        border-radius: 8px;
        margin-bottom: 1rem;
        color: white;
    }}
    .brand-header h1 {{ margin: 0; font-size: 1.6rem; font-weight: 700; }}
    .brand-header p  {{ margin: 0.2rem 0 0; opacity: 0.85; font-size: 0.9rem; }}

    /* KB stats box */
    .kb-stats {{
        border-left: 3px solid {ERICSSON_BLUE};
        padding: 0.6rem 0.9rem;
        border-radius: 4px;
        font-size: 0.82rem;
        line-height: 1.8;
        opacity: 0.9;
    }}
</style>
""", unsafe_allow_html=True)

st.markdown("""
<div class="brand-header">
    <h1>QA-AI-Hub</h1>
    <p>Ask anything about source code, tickets, and documents &mdash; powered by GPT-4o</p>
</div>
""", unsafe_allow_html=True)


# ── Load knowledge base ──────────────────────────────────────────────────────
@st.cache_resource
def get_retriever():
    with st.spinner("Loading knowledge base..."):
        return load_retriever(k=8)

try:
    retriever = get_retriever()
except Exception as e:
    st.error(f"Failed to load knowledge base: {e}")
    st.info("Make sure you have run 'python src/ingest.py' first.")
    st.stop()


# ── KB stats from ChromaDB (sqlite3, no extra deps) ─────────────────────────
@st.cache_data(ttl=300)
def get_kb_stats():
    db_path = os.path.join(os.getenv("CHROMA_PERSIST_DIR", "./chroma_db"), "chroma.sqlite3")
    if not os.path.exists(db_path):
        return None
    try:
        conn = sqlite3.connect(db_path)
        cur = conn.cursor()
        cur.execute("SELECT COUNT(*) FROM embeddings")
        total = cur.fetchone()[0]
        cur.execute("""
            SELECT string_value, COUNT(*) FROM embedding_metadata
            WHERE key = 'source_type' GROUP BY string_value
        """)
        by_type = {row[0]: row[1] for row in cur.fetchall()}
        cur.execute("""
            SELECT MAX(string_value) FROM embedding_metadata
            WHERE key = 'file_mtime_iso'
        """)
        last_updated = (cur.fetchone()[0] or '')[:10]
        conn.close()
        return {"total": total, "by_type": by_type, "last_updated": last_updated}
    except Exception:
        return None


# ── Sidebar ──────────────────────────────────────────────────────────────────
with st.sidebar:
    st.markdown("### Knowledge Base")
    stats = get_kb_stats()
    if stats:
        code_n   = stats["by_type"].get("code", 0)
        ticket_n = stats["by_type"].get("ticket", 0)
        doc_n    = stats["by_type"].get("document", 0)
        st.markdown(f"""
<div class="kb-stats">
  <b>{stats['total']:,}</b> chunks indexed<br>
  Code: {code_n:,} &nbsp;|&nbsp; Tickets: {ticket_n:,} &nbsp;|&nbsp; Docs: {doc_n:,}<br>
  Last updated: <b>{stats['last_updated'] or '—'}</b>
</div>
""", unsafe_allow_html=True)

    st.markdown("---")
    st.markdown("**Sample Questions**")

    SAMPLES = [
        "What does ClickTrackController do?",
        "What is GstSearchProvider responsible for?",
        "What constants are defined in the project?",
        "What are the latest ticket requirements?",
        "Summarize the main features in the documents.",
        "How do I create ETR pages?",
    ]

    for q in SAMPLES:
        if st.button(q, use_container_width=True, key=q):
            st.session_state.pending_question = q

    st.divider()
    if st.button("Clear chat history", use_container_width=True):
        st.session_state.messages = []
        st.rerun()


# ── Chat history ─────────────────────────────────────────────────────────────
if "messages" not in st.session_state:
    st.session_state.messages = []

for msg in st.session_state.messages:
    with st.chat_message(msg["role"]):
        st.markdown(msg["content"])
        if msg["role"] == "assistant" and "sources" in msg:
            with st.expander(f"View sources ({len(msg['sources'])} chunks)"):
                for src in msg["sources"]:
                    date_label = f" · *{src.get('date', '')}*" if src.get('date') else ""
                    st.markdown(f"**[{src['type']}]** `{src['name']}`{date_label}")
                    st.text(src['preview'])
                    st.divider()


# ── Chat input ────────────────────────────────────────────────────────────────
question = st.chat_input("Ask about the project...")
if hasattr(st.session_state, 'pending_question'):
    question = st.session_state.pending_question
    del st.session_state.pending_question

if question:
    st.session_state.messages.append({"role": "user", "content": question})
    with st.chat_message("user"):
        st.markdown(question)

    with st.chat_message("assistant"):
        with st.spinner("Searching codebase, tickets, and documents..."):
            source_docs = retriever.invoke(question)
            sources = [{
                'type'   : doc.metadata.get('source_type', '?').upper(),
                'name'   : doc.metadata.get('file_path') or doc.metadata.get('file_name', 'Unknown'),
                'date'   : (doc.metadata.get('file_mtime_iso', '') or '')[:10],
                'preview': doc.page_content[:200] + " ..."
            } for doc in source_docs]

        with st.spinner("Generating answer with GPT-4o..."):
            try:
                # Pass all messages except the current user question (last item)
                chat_history = st.session_state.messages[:-1]
                answer = ask(question, retriever, docs=source_docs, history=chat_history)
            except Exception as e:
                err_str = str(e).lower()
                if "429" in err_str or "rate limit" in err_str or "too many requests" in err_str:
                    answer = "⚠️ **Rate limit reached** on GitHub Models API. Please wait ~1 minute and try again."
                else:
                    answer = f"⚠️ **Error generating answer:** {e}"

        st.markdown(answer)
        with st.expander(f"View sources ({len(sources)} chunks)"):
            for src in sources:
                date_label = f" · *{src['date']}*" if src['date'] else ""
                st.markdown(f"**[{src['type']}]** `{src['name']}`{date_label}")
                st.text(src['preview'])
                st.divider()

    st.session_state.messages.append({
        "role": "assistant", "content": answer, "sources": sources
    })
