"""
QUERY PIPELINE
Uses:
- Local SentenceTransformer for embedding (free, no API key)
- GitHub Models API with GPT-4o for answering (uses Copilot license)
"""

import os
import re
import time
from typing import List
from dotenv import load_dotenv
from openai import OpenAI
from langchain_community.embeddings import SentenceTransformerEmbeddings
from langchain_community.vectorstores import Chroma
from langchain.schema import BaseRetriever, Document

# Load environment variables from .env file
load_dotenv()

# Configuration: ChromaDB persistence directory and collection name
CHROMA_DIR   = os.getenv("CHROMA_PERSIST_DIR", "./chroma_db")
COLLECTION   = os.getenv("CHROMA_COLLECTION",  "qa_hub_poc")
# GitHub personal access token for Models API authentication
GITHUB_TOKEN = os.getenv("GITHUB_TOKEN")

# Initialize OpenAI client pointing to GitHub Models API endpoint
# This allows using GPT-4o through GitHub Copilot subscription (no separate OpenAI API key needed)
client = OpenAI(
    base_url="https://models.inference.ai.azure.com",
    api_key=GITHUB_TOKEN
)

# System prompt template for the LLM
# This instructs the model to answer based only on provided context and cite sources
SYSTEM_PROMPT = """You are an AI assistant for a software development project.
Answer questions about the project's source code, tickets, and documents.

Rules:
1. Answer based ONLY on the CONTEXT provided below. Do not use outside knowledge.
2. ALWAYS provide an answer using whatever is available in the context. If the information is partial, incomplete, or only tangentially related — still share it and note the limitation. ONLY say "I could not find this information" if the CONTEXT section is completely empty or contains zero tokens relevant to the question.
3. For comparison questions (e.g. "how does X compare to ticket requirements"), extract relevant details from each source type (code, ticket, document) separately and compare them.
4. Always cite your sources: file name or document name.
5. Keep answers concise and structured.
6. Each source shows its "updated" date. When sources conflict on the same topic, treat the more recently updated source as authoritative.

CONTEXT:
{context}
"""


def _extract_code_identifiers(text: str) -> list[str]:
    """
    Extract potential C# class/method names (CamelCase or PascalCase words)
    from a query string. These are used for metadata-filtered retrieval.
    """
    return re.findall(r'\b[A-Z][a-zA-Z0-9]{2,}\b', text)


# Default per-source retrieval budget (overridden dynamically by _get_k_per_type).
_K_DEFAULT: dict = {'code': 4, 'ticket': 3, 'document': 1}  # total = 8 = default k

# Signals that shift budget toward tickets or documents.
_TICKET_SIGNALS = re.compile(
    r'\b(ticket|bug|issue|task|story|DMD|sprint|backlog|report)\b',
    re.IGNORECASE
)
_DOC_SIGNALS = re.compile(
    r'\b(document|guide|how.?to|spec|readme|h\u01b0\u1edbng\s+d\u1eabn|t\u00e0i\s+li\u1ec7u)\b',
    re.IGNORECASE
)


def _get_k_per_type(question: str) -> dict:
    """
    Adjust per-source retrieval budget based on query intent signals.

    Default: code-heavy (4/3/1). Shifts to ticket-heavy (2/5/1) when ticket
    keywords detected, or doc-heavy (2/3/3) when document keywords detected.
    All modes sum to 8 (= default k).
    """
    k = dict(_K_DEFAULT)
    if _TICKET_SIGNALS.search(question):
        k['code'], k['ticket'] = 2, 5   # 2+5+1 = 8
    elif _DOC_SIGNALS.search(question):
        k['code'], k['document'] = 2, 3  # 2+3+3 = 8
    return k


def _dedup_by_recency(docs: list) -> list:
    """
    Tầng 3: When the same code symbol or document appears multiple times
    (e.g., old and new version both retrieved), keep only the most recently
    modified chunk per logical topic.

    Topic key:
      code  → (class_name, method_name/chunk_type)  — same method from different files
      other → (source_type, file_path)              — same doc from different ingest cycles

    ISO strings are lexicographically comparable: "2026-06-20" > "2024-11-05"
    Chunks without file_mtime_iso (old ingest) are kept as-is.
    """
    best: dict    = {}   # topic_key → most-recent doc
    unkeyed: list = []   # docs with no dedup key (keep all)

    for doc in docs:
        meta = doc.metadata
        src  = meta.get('source_type', '')

        if src == 'code':
            cls  = meta.get('class_name', '')
            meth = meta.get('method_name') or meta.get('chunk_type', '')
            key  = f"code::{cls}::{meth}" if cls else None
        else:
            fp  = meta.get('file_path', '')
            key = f"{src}::{fp}" if fp else None

        if not key:
            unkeyed.append(doc)
            continue

        if key not in best:
            best[key] = doc
        else:
            cur_mtime  = meta.get('file_mtime_iso', '')
            prev_mtime = best[key].metadata.get('file_mtime_iso', '')
            # Only replace if current chunk has a newer timestamp
            if cur_mtime and cur_mtime > prev_mtime:
                best[key] = doc

    return list(best.values()) + unkeyed


def _retrieve_per_source(question: str, vectorstore) -> List[Document]:
    """
    Search each source type independently with its own dedicated top-K budget.

    Replaces the hard-quota approach: instead of forcing minimum chunks per type
    after a single global similarity search, each type gets its own search.
    Returned chunks are relevant by construction — no irrelevant chunks forced in.
    """
    seen: set  = set()
    merged: list = []
    for src_type, k in _get_k_per_type(question).items():
        try:
            docs = vectorstore.similarity_search(
                question, k=k,
                filter={"source_type": {"$eq": src_type}}
            )
            for doc in docs:
                key = (doc.metadata.get('file_path', ''), doc.page_content[:80])
                if key not in seen:
                    seen.add(key)
                    merged.append(doc)
        except Exception:
            pass
    return merged


def _smart_retrieve(question: str, vectorstore, k: int = 8) -> List[Document]:
    """
    Multi-stage retrieval:
    1. Ticket ID search: detect DMD-XXXX or numeric IDs → $contains on ticket content
    2. ALL-CAPS acronym search → $contains across source types
    3. Code metadata filter: class/method names (PascalCase) + auto class_header enrichment
    4. Per-source similarity search: dedicated top-K per type via _K_DEFAULT config
    Final: _dedup_by_recency → keep newest version of same symbol/file
    """
    results = []
    seen = set()

    def _add(docs):
        for doc in docs:
            key = (doc.metadata.get('file_path', ''), doc.page_content[:80])
            if key not in seen:
                seen.add(key)
                results.append(doc)

    def _fetch_class_header(class_name: str):
        try:
            raw = vectorstore.get(
                where={"$and": [
                    {"class_name": {"$eq": class_name}},
                    {"chunk_type": {"$eq": "class_header"}}
                ]}
            )
            if raw and raw.get('documents'):
                from langchain.schema import Document as D
                _add([D(page_content=raw['documents'][0],
                        metadata=raw['metadatas'][0] if raw.get('metadatas') else {})])
        except Exception:
            pass

    # Stage 1: Ticket ID search — detect DMD-XXXX, ADO IDs, numeric ticket IDs
    ticket_ids = re.findall(r'\bDMD-\d+\b', question, re.IGNORECASE)
    numeric_ids = re.findall(r'\b\d{4,6}\b', question)
    for tid in ticket_ids + numeric_ids:
        try:
            raw = vectorstore.get(
                where={"source_type": {"$eq": "ticket"}},
                where_document={"$contains": tid}
            )
            if raw and raw.get('documents'):
                from langchain.schema import Document as D
                _add([D(page_content=raw['documents'][i],
                        metadata=raw['metadatas'][i])
                      for i in range(len(raw['documents']))])
        except Exception:
            pass

    # Stage 1b: Compound PascalCase product/feature name search in tickets and documents.
    # Must run BEFORE Stage 2 (ALL-CAPS acronym search) to avoid being displaced by
    # broad keyword floods. Catches mixed-case product names like "OptiID", "XyzManager"
    # that embedding models treat poorly and Stage 2 (ALL-CAPS only) misses entirely.
    # Pattern: starts uppercase, has at least one internal uppercase letter → compound name.
    compound_pascal = re.findall(r'\b[A-Z][a-z]+[A-Z][a-zA-Z0-9]*\b', question)
    for term in compound_pascal:
        for src_type in ['ticket', 'document']:
            try:
                raw = vectorstore.get(
                    where={"source_type": {"$eq": src_type}},
                    where_document={"$contains": term}
                )
                if raw and raw.get('documents'):
                    from langchain.schema import Document as D
                    _add([D(page_content=raw['documents'][i],
                            metadata=raw['metadatas'][i])
                          for i in range(len(raw['documents']))])
            except Exception:
                pass

    # Stage 2: ALL-CAPS acronym search across tickets + documents
    # Handles terms like WAVE, SEO, CMS, API that embedding models treat as unknown words
    # — semantic similarity alone won't find them, but $contains text search will
    # Skip 2-letter acronyms (AI, UI, JS, BE, FE, IT, HR...) — too generic, pollute results
    _COMMON_2CHAR = {'AI', 'UI', 'JS', 'FE', 'BE', 'IT', 'HR', 'PR', 'QA', 'DB', 'VM', 'OS'}
    acronyms = [a for a in re.findall(r'\b[A-Z]{3,}\b', question)
                if a not in _COMMON_2CHAR]
    for acronym in acronyms:
        for src_type in ['ticket', 'document', 'code']:
            try:
                raw = vectorstore.get(
                    where={"source_type": {"$eq": src_type}},
                    where_document={"$contains": acronym}
                )
                if raw and raw.get('documents'):
                    from langchain.schema import Document as D
                    _add([D(page_content=raw['documents'][i],
                            metadata=raw['metadatas'][i])
                          for i in range(len(raw['documents']))])
            except Exception:
                pass

    # Stage 3: Code metadata filter (PascalCase class/method names)
    # Also convert ALL-CAPS acronyms to PascalCase so "ETR" finds "EtrArticlePage"
    acronym_as_pascal = [a.capitalize() for a in re.findall(r'\b[A-Z]{2,}\b', question)]
    identifiers = _extract_code_identifiers(question) + acronym_as_pascal
    if identifiers:
        for ident in identifiers:
            for field in ['method_name', 'class_name']:
                try:
                    filtered = vectorstore.similarity_search(
                        question, k=k,
                        filter={field: {"$eq": ident}}
                    )
                    _add(filtered)
                    for doc in filtered:
                        if doc.metadata.get('chunk_type') == 'method':
                            cn = doc.metadata.get('class_name')
                            if cn:
                                _fetch_class_header(cn)
                except Exception:
                    pass

    # Stage 4: Per-source similarity search — each type gets dedicated relevance-ranked slots.
    # Handles doc/ticket underrepresentation without forcing irrelevant chunks into context.
    _add(_retrieve_per_source(question, vectorstore))

    # Final: recency dedup — same code symbol or same file, keep newest version
    results = _dedup_by_recency(results)

    return results[:k]


class SmartRetriever(BaseRetriever):
    """
    LangChain-compatible retriever that does metadata-filtered search
    for class/method names before falling back to MMR vector search.
    """
    vectorstore: object
    k: int = 8

    class Config:
        arbitrary_types_allowed = True

    def _get_relevant_documents(self, query: str) -> List[Document]:
        return _smart_retrieve(query, self.vectorstore, self.k)

    async def _aget_relevant_documents(self, query: str) -> List[Document]:
        return self._get_relevant_documents(query)


def load_retriever(k: int = 8):
    """
    Load ChromaDB and return a SmartRetriever with metadata-aware retrieval.

    Args:
        k: Number of chunks to retrieve (default: 8)

    Returns:
        SmartRetriever instance (LangChain-compatible)
    """
    embeddings = SentenceTransformerEmbeddings(model_name="all-MiniLM-L6-v2")

    vectorstore = Chroma(
        persist_directory=CHROMA_DIR,
        embedding_function=embeddings,
        collection_name=COLLECTION
    )

    return SmartRetriever(vectorstore=vectorstore, k=k)


def format_docs(docs) -> str:
    """
    Format retrieved document chunks into a context string for the LLM.
    No truncation — content is kept intact to preserve semantic meaning.
    """
    formatted = []
    for doc in docs:
        meta  = doc.metadata
        src   = meta.get('source_type', 'unknown').upper()
        mtime = meta.get('file_mtime_iso', '')
        date_str = f" | updated: {mtime[:10]}" if mtime else ""
        label = f"[{src} | {meta.get('file_path', meta.get('file_name', '?'))}{date_str}]"
        formatted.append(f"{label}\n{doc.page_content}")

    return "\n\n---\n\n".join(formatted)


MAX_CONTEXT_CHARS = 20000  # ~5000 tokens — safe limit for GitHub Models API (8000 tokens)


def _pick_chunks_within_budget(docs: list, budget: int = MAX_CONTEXT_CHARS) -> list:
    """
    Select as many top-ranked chunks as possible without exceeding the token budget.
    Priority: keep chunks in order (most relevant first), drop from the end if over budget.
    """
    selected = []
    total = 0
    for doc in docs:
        size = len(doc.page_content)
        if total + size > budget:
            # If even a single chunk exceeds budget, include it partially as last resort
            if not selected:
                selected.append(doc)
            break
        selected.append(doc)
        total += size
    return selected


def ask(question: str, retriever, docs=None, history: list | None = None) -> str:
    """
    Retrieve relevant chunks and generate answer via GitHub Models API.

    Args:
        question: User's question string
        retriever: ChromaDB retriever object
        docs: Pre-retrieved documents (skips retrieval if provided)
        history: Previous chat messages [{"role": "user"|"assistant", "content": str}]
                 Used to give GPT-4o conversation context for follow-up questions.

    Returns:
        Generated answer from GPT-4o as string
    """
    # Step 1: Retrieve top-k relevant documents (skip if already retrieved)
    if docs is None:
        docs = retriever.get_relevant_documents(question)

    # Step 2: Drop chunks that would push context over token budget (no truncation)
    docs = _pick_chunks_within_budget(docs)

    # Step 3: Format documents into a structured context string
    context = format_docs(docs)

    # Step 4: Build message list — system prompt + recent history + current question
    # Limit history to last 6 messages (3 exchanges) to stay within token budget
    recent_history = [
        {"role": msg["role"], "content": msg["content"]}
        for msg in (history or [])[-6:]
        if msg["role"] in ("user", "assistant")
    ]
    messages = [
        {"role": "system", "content": SYSTEM_PROMPT.format(context=context)},
        *recent_history,
        {"role": "user", "content": question}
    ]

    # Step 5: Call GPT-4o via GitHub Models API with retry on rate limit
    max_retries = 2
    retry_delay = 30  # seconds — GitHub Models free tier resets within ~1 minute
    last_error = None

    for attempt in range(max_retries + 1):
        try:
            response = client.chat.completions.create(
                model="gpt-4o",
                messages=messages,
                temperature=0,
                max_tokens=2048
            )
            return response.choices[0].message.content

        except Exception as e:
            last_error = e
            err_str = str(e).lower()
            is_rate_limit = "429" in err_str or "rate limit" in err_str or "too many requests" in err_str
            if is_rate_limit and attempt < max_retries:
                print(f"[QA-Hub] Rate limit hit — waiting {retry_delay}s before retry {attempt + 1}/{max_retries}...")
                time.sleep(retry_delay)
            else:
                raise

    raise last_error


def build_rag_chain():
    """
    Build and return the complete RAG chain components.

    This function initializes the retriever and returns it along with
    the ask function for use in the Streamlit app (app.py).

    Returns:
        Tuple of (retriever, ask_function)
    """
    # Initialize retriever with k=8 for broader context coverage
    retriever = load_retriever(k=8)

    # Return both the retriever object and the ask function reference
    return retriever, ask