"""
INGESTION PIPELINE
Load data from 3 sources -> Chunk -> Embed (local) -> Store in ChromaDB
- 1_code   : C# source files (recursive)
- 2_tickets: .txt ticket files
- 3_docs   : .txt, .docx, .xlsx document files

Run: python src/ingest.py
"""

import os
from datetime import datetime
from dotenv import load_dotenv
import re
from langchain_community.document_loaders import TextLoader
from langchain_community.embeddings import SentenceTransformerEmbeddings
from langchain_community.vectorstores import Chroma
from langchain.schema import Document
from langchain.text_splitter import RecursiveCharacterTextSplitter
from docx import Document as DocxDocument
from openpyxl import load_workbook

# Load environment variables from .env file
load_dotenv()

# --- CONFIG ---
# ChromaDB configuration: where to persist the vector database and collection name
CHROMA_DIR  = os.getenv("CHROMA_PERSIST_DIR", "./chroma_db")
COLLECTION  = os.getenv("CHROMA_COLLECTION",  "qa_hub_poc")

# Data source directories: where raw files are stored before ingestion
CODE_DIR    = "./data/1_code"      # C# source code files
TICKETS_DIR = "./data/2_tickets"   # Ticket/issue .txt files
DOCS_DIR    = "./data/3_docs"      # Documentation .txt, .docx, .xlsx document files


# --- STEP 1: LOAD ---

def load_code_files(folder: str) -> list[Document]:
    """
    Recursively load C# source files from a directory.

    Args:
        folder: Root directory to scan for code files

    Returns:
        List of LangChain Document objects with metadata

    Skips: bin, obj, .git, node_modules directories
    """
    docs = []
    # File extensions to include in the ingestion
    extensions = ['.cs', '.csproj', '.md', '.txt']
    # Directories to skip during recursive traversal
    skip_dirs  = {'bin', 'obj', '.git', 'node_modules'}

    # Recursively walk through all subdirectories
    for root, dirs, files in os.walk(folder):
        # Filter out skip_dirs in-place to prevent os.walk from entering them
        dirs[:] = [d for d in dirs if d not in skip_dirs]

        for fname in files:
            # Skip files that don't match our target extensions
            if not any(fname.endswith(ext) for ext in extensions):
                continue

            # Build full and relative file paths
            path     = os.path.join(root, fname)
            rel_path = os.path.relpath(path, folder)

            # Try loading with UTF-8 first, fallback to latin-1 if fails
            try:
                loader = TextLoader(path, encoding='utf-8')
                loaded = loader.load()
            except UnicodeDecodeError:

                
                try:
                    loader = TextLoader(path, encoding='latin-1')
                    loaded = loader.load()
                except Exception as e:
                    print(f"  [SKIP] {fname}: {e}")
                    continue

            # Add metadata to each loaded document
            for doc in loaded:
                doc.metadata.update({
                    'source_type'   : 'code',     # Tag as code for chunking strategy
                    'file_name'     : fname,      # Original filename
                    'file_path'     : rel_path,   # Relative path for citation
                    'language'     : 'csharp',    # Programming language
                    'file_mtime_iso': datetime.fromtimestamp(os.path.getmtime(path)).isoformat(),
                    'ingested_at'   : datetime.now().isoformat()
                })

            docs.extend(loaded)
            print(f"  [OK] Code: {rel_path}")

    return docs


def load_txt_files(folder: str, source_type: str) -> list[Document]:
    """
    Load all .txt files from a folder and subfolders (recursive).

    Args:
        folder: Root directory containing .txt files
        source_type: Type tag for metadata ('ticket' or 'document')

    Returns:
        List of LangChain Document objects with metadata
    """
    docs = []

    # Check if folder exists before processing
    if not os.path.exists(folder):
        print(f"  [WARN] Folder not found: {folder}")
        return docs

    # Recursively walk through all subdirectories
    for root, dirs, files in os.walk(folder):
        for fname in files:
            # Only process .txt files
            if not fname.endswith('.txt'):
                continue

            path = os.path.join(root, fname)

            # Try loading with UTF-8, fallback to latin-1 for compatibility
            try:
                loader = TextLoader(path, encoding='utf-8')
                loaded = loader.load()
            except UnicodeDecodeError:
                loader = TextLoader(path, encoding='latin-1')
                loaded = loader.load()

            # Add metadata to distinguish ticket vs document files
            for doc in loaded:
                doc.metadata.update({
                    'source_type'   : source_type,  # 'ticket' or 'document'
                    'file_name'     : fname,        # Original filename
                    'file_path'     : path,         # Full file path for citation
                    'file_mtime_iso': datetime.fromtimestamp(os.path.getmtime(path)).isoformat(),
                    'ingested_at'   : datetime.now().isoformat()
                })

            docs.extend(loaded)
            print(f"  [OK] {source_type.capitalize()}: {fname}")

    return docs


def load_docx_files(folder: str, source_type: str = 'document') -> list[Document]:
    """
    Load all .docx files from a folder and subfolders (recursive).

    Args:
        folder: Root directory to scan for .docx files
        source_type: Type tag for metadata (default: 'document')

    Returns:
        List of LangChain Document objects with metadata
    """
    docs = []

    if not os.path.exists(folder):
        print(f"  [WARN] Folder not found: {folder}")
        return docs

    # Recursively walk through all subdirectories
    for root, dirs, files in os.walk(folder):
        for fname in files:
            if not fname.endswith('.docx'):
                continue

            path = os.path.join(root, fname)

            try:
                # Load Word document
                docx_doc = DocxDocument(path)
                
                # Extract text from all paragraphs
                text_content = []
                for para in docx_doc.paragraphs:
                    if para.text.strip():
                        text_content.append(para.text)
                
                # Extract text from tables if any
                for table in docx_doc.tables:
                    for row in table.rows:
                        row_text = [cell.text for cell in row.cells]
                        text_content.append(" | ".join(row_text))
                
                combined_text = "\n".join(text_content)

                if not combined_text.strip():
                    print(f"  [SKIP] {fname}: Empty document")
                    continue

                # Create Document object
                doc = Document(
                    page_content=combined_text,
                    metadata={
                        'source_type'   : source_type,
                        'file_name'     : fname,
                        'file_path'     : path,
                        'file_format'   : 'docx',
                        'file_mtime_iso': datetime.fromtimestamp(os.path.getmtime(path)).isoformat(),
                        'ingested_at'   : datetime.now().isoformat()
                    }
                )

                docs.append(doc)
                print(f"  [OK] Document: {fname}")

            except Exception as e:
                print(f"  [SKIP] {fname}: {e}")

    return docs


def load_xlsx_files(folder: str, source_type: str = 'document') -> list[Document]:
    """
    Load all .xlsx files from a folder and subfolders (recursive).

    Args:
        folder: Root directory to scan for .xlsx files
        source_type: Type tag for metadata (default: 'document')

    Returns:
        List of LangChain Document objects with metadata
    """
    docs = []

    if not os.path.exists(folder):
        print(f"  [WARN] Folder not found: {folder}")
        return docs

    # Recursively walk through all subdirectories
    for root, dirs, files in os.walk(folder):
        for fname in files:
            if not fname.endswith('.xlsx'):
                continue

            path = os.path.join(root, fname)

            try:
                # Load Excel workbook
                wb = load_workbook(path)
                text_content = []

                # Iterate through all sheets
                for sheet_name in wb.sheetnames:
                    ws = wb[sheet_name]
                    
                    # Add sheet name as header
                    text_content.append(f"Sheet: {sheet_name}")
                    text_content.append("-" * 40)

                    # Extract text from cells
                    for row in ws.iter_rows(values_only=True):
                        # Filter out None values and convert to strings
                        row_text = [str(cell) if cell is not None else "" for cell in row]
                        # Join with separator, skip empty rows
                        row_str = " | ".join(row_text).strip()
                        if row_str and row_str != "|":
                            text_content.append(row_str)

                    text_content.append("")  # Add spacing between sheets

                combined_text = "\n".join(text_content)

                if not combined_text.strip():
                    print(f"  [SKIP] {fname}: Empty spreadsheet")
                    continue

                # Create Document object
                doc = Document(
                    page_content=combined_text,
                    metadata={
                        'source_type'   : source_type,
                        'file_name'     : fname,
                        'file_path'     : path,
                        'file_format'   : 'xlsx',
                        'file_mtime_iso': datetime.fromtimestamp(os.path.getmtime(path)).isoformat(),
                        'ingested_at'   : datetime.now().isoformat()
                    }
                )

                docs.append(doc)
                print(f"  [OK] Document: {fname}")

            except Exception as e:
                print(f"  [SKIP] {fname}: {e}")

    return docs


# --- C# SEMANTIC CHUNKING HELPERS ---

# Matches C# type declarations: class, struct, interface, enum, record
_CS_TYPE_DECL = re.compile(
    r'(?m)^[ \t]*(?:(?:public|private|internal|protected|abstract|sealed|static|partial|new|unsafe)\s+)*'
    r'(?:class|interface|struct|enum|record)\s+'
    r'(?P<name>\w+)'
)

# Matches C# method declarations — requires at least one access/modifier keyword
_METHOD_MODS = (
    r'public|private|protected|internal|static|virtual|override|'
    r'abstract|async|sealed|new|extern|unsafe|partial|readonly'
)
_CS_METHOD_DECL = re.compile(
    r'(?m)^[ \t]*(?:(?:' + _METHOD_MODS + r')\s+)+'
    r'(?!(?:class|struct|interface|enum|record)\s)'
    r'(?:[^\n(=;]+?\s)?'           # Optional return type (no = or ; to avoid field init false positives)
    r'(?P<name>[A-Za-z_~]\w*)\s*'
    r'(?:<[^(>]*>)?\s*\(',       # Optional generic params + opening paren
)

_CSHARP_SKIP_NAMES = frozenset({
    'if', 'else', 'for', 'foreach', 'while', 'switch', 'using',
    'return', 'throw', 'new', 'typeof', 'nameof', 'sizeof',
    'default', 'base', 'this', 'catch', 'finally', 'lock',
})


def _find_matching_brace(text: str, start: int) -> int:
    """Find closing '}' matching '{' at position start, skipping strings/comments."""
    depth = 0
    i = start
    n = len(text)
    while i < n:
        if text[i:i+2] == '//':
            nl = text.find('\n', i + 2)
            i = nl + 1 if nl != -1 else n
            continue
        if text[i:i+2] == '/*':
            ec = text.find('*/', i + 2)
            i = ec + 2 if ec != -1 else n
            continue
        if text[i:i+2] == '@"':
            i += 2
            while i < n:
                if text[i:i+2] == '""':
                    i += 2
                elif text[i] == '"':
                    i += 1
                    break
                else:
                    i += 1
            continue
        if text[i] == '"':
            i += 1
            while i < n:
                if text[i] == '\\':
                    i += 2
                elif text[i] == '"':
                    i += 1
                    break
                else:
                    i += 1
            continue
        if text[i] == "'":
            i += 1
            while i < n:
                if text[i] == '\\':
                    i += 2
                elif text[i] == "'":
                    i += 1
                    break
                else:
                    i += 1
            continue
        if text[i] == '{':
            depth += 1
        elif text[i] == '}':
            depth -= 1
            if depth == 0:
                return i
        i += 1
    return -1


def _find_matching_paren(text: str, start: int) -> int:
    """Find closing ')' matching '(' at position start, skipping strings/comments."""
    depth = 0
    i = start
    n = len(text)
    while i < n:
        if text[i:i+2] == '//':
            nl = text.find('\n', i + 2)
            i = nl + 1 if nl != -1 else n
            continue
        if text[i:i+2] == '/*':
            ec = text.find('*/', i + 2)
            i = ec + 2 if ec != -1 else n
            continue
        if text[i:i+2] == '@"':
            i += 2
            while i < n:
                if text[i:i+2] == '""':
                    i += 2
                elif text[i] == '"':
                    i += 1
                    break
                else:
                    i += 1
            continue
        if text[i] == '"':
            i += 1
            while i < n:
                if text[i] == '\\':
                    i += 2
                elif text[i] == '"':
                    i += 1
                    break
                else:
                    i += 1
            continue
        if text[i] == '(':
            depth += 1
        elif text[i] == ')':
            depth -= 1
            if depth == 0:
                return i
        i += 1
    return -1


def _extract_methods_as_chunks(class_content: str, class_name: str, base_meta: dict) -> list:
    """Extract individual C# methods from a class body as separate Document chunks."""
    method_spans = []

    for match in _CS_METHOD_DECL.finditer(class_content):
        method_name = match.group('name')
        if method_name in _CSHARP_SKIP_NAMES:
            continue

        paren_open = match.end() - 1  # position of '('
        paren_close = _find_matching_paren(class_content, paren_open)
        if paren_close == -1:
            continue

        # Find '{' or ';' after closing paren (handles multi-line signatures)
        brace_start = semicolon_pos = -1
        for j in range(paren_close + 1, min(paren_close + 300, len(class_content))):
            c = class_content[j]
            if c == '{':
                brace_start = j
                break
            elif c == ';':
                semicolon_pos = j
                break

        if brace_start != -1:
            brace_end = _find_matching_brace(class_content, brace_start)
            if brace_end == -1:
                continue
            method_content = class_content[match.start():brace_end + 1]
            method_spans.append((match.start(), brace_end + 1, method_name, method_content))
        elif semicolon_pos != -1:
            # Abstract / interface method (no body)
            method_content = class_content[match.start():semicolon_pos + 1]
            method_spans.append((match.start(), semicolon_pos + 1, method_name, method_content))

    if not method_spans:
        return []

    chunks = []

    # Class header chunk: fields/properties/constructors before first matched method
    header = class_content[:method_spans[0][0]].rstrip()
    if len(header.strip()) > 20:
        chunks.append(Document(
            page_content=header,
            metadata={**base_meta, 'class_name': class_name, 'chunk_type': 'class_header'}
        ))

    for _, _, method_name, method_content in method_spans:
        chunks.append(Document(
            page_content=method_content,
            metadata={**base_meta, 'class_name': class_name, 'method_name': method_name, 'chunk_type': 'method'}
        ))

    return chunks


def chunk_csharp_by_class_and_method(doc: Document) -> list:
    """
    Chunk a C# Document by class/struct/interface declarations and method bodies.
    Returns one chunk per method plus a class header chunk for fields/properties.
    Files with no class declarations are returned as a single chunk.
    """
    content = doc.page_content
    base_meta = doc.metadata.copy()

    type_matches = list(_CS_TYPE_DECL.finditer(content))
    if not type_matches:
        return [doc]

    chunks = []

    # Preamble chunk: using directives / namespace header before first type
    preamble = content[:type_matches[0].start()].strip()
    if len(preamble) > 30:
        chunks.append(Document(
            page_content=preamble,
            metadata={**base_meta, 'chunk_type': 'preamble'}
        ))

    for match in type_matches:
        type_name = match.group('name')

        brace_start = content.find('{', match.end())
        if brace_start == -1:
            continue

        brace_end = _find_matching_brace(content, brace_start)
        if brace_end == -1:
            brace_end = len(content) - 1

        type_content = content[match.start():brace_end + 1]
        method_chunks = _extract_methods_as_chunks(type_content, type_name, base_meta)

        if method_chunks:
            chunks.extend(method_chunks)
        else:
            # No methods extracted — whole class as one chunk
            chunks.append(Document(
                page_content=type_content,
                metadata={**base_meta, 'class_name': type_name, 'chunk_type': 'class'}
            ))

    return chunks if chunks else [doc]


# --- STEP 2: CHUNK ---

def chunk_documents(docs: list[Document]) -> list[Document]:
    """
    Chunk documents using source-type-specific strategies:
    - Code    : chunk by C# class and method boundaries (1 chunk per method)
    - Ticket  : no splitting — each ticket file = 1 chunk
    - Document: no splitting — each document file = 1 chunk

    Args:
        docs: List of full documents to chunk

    Returns:
        List of chunked documents with preserved metadata
    """
    chunks = []
    _doc_splitter = RecursiveCharacterTextSplitter(chunk_size=1000, chunk_overlap=200)

    for doc in docs:
        source_type = doc.metadata.get('source_type')

        if source_type == 'code':
            # Code: parse C# and extract 1 chunk per class/method
            chunks.extend(chunk_csharp_by_class_and_method(doc))

        elif source_type == 'document':
            # Document: split long files into chunks with overlap
            split_docs = _doc_splitter.split_documents([doc])
            chunks.extend(split_docs)

        else:
            # Ticket: keep each file as a single chunk (tickets are short ~500 chars)
            chunks.append(doc)

    return chunks


# --- STEP 3: EMBED & STORE ---

def build_vectorstore(chunks: list[Document]) -> Chroma:
    """
    Embed document chunks and store in ChromaDB vector database.

    Uses local SentenceTransformer for embeddings:
    - Model: all-MiniLM-L6-v2 (~90MB, auto-downloaded on first run)
    - Runs on CPU, no GPU required
    - Free, no API key needed
    - Generates 384-dimensional vectors

    Args:
        chunks: List of chunked documents to embed

    Returns:
        ChromaDB vectorstore instance
    """
    print(f"\n  Embedding {len(chunks)} chunks using local model ...")
    print("  (First run downloads ~90MB model — please wait)")

    BATCH_SIZE = 2000  # ChromaDB max batch is ~5461; use 2000 to stay safe

    try:
        # Initialize local embedding model (no API calls)
        embeddings = SentenceTransformerEmbeddings(
            model_name="all-MiniLM-L6-v2"  # Lightweight model for semantic similarity
        )

        # Delete existing collection so re-ingest is a clean replace, not append
        import chromadb as _chromadb
        try:
            _client = _chromadb.PersistentClient(path=CHROMA_DIR)
            _client.delete_collection(COLLECTION)
            print(f"  Cleared existing collection '{COLLECTION}'")
        except Exception:
            pass  # Collection doesn't exist yet — fine

        # Create collection with the first batch
        first_batch = chunks[:BATCH_SIZE]
        vectorstore = Chroma.from_documents(
            documents=first_batch,
            embedding=embeddings,
            persist_directory=CHROMA_DIR,
            collection_name=COLLECTION
        )
        print(f"  Batch 1/{-(-len(chunks)//BATCH_SIZE)}: {len(first_batch)} chunks stored")

        # Add remaining chunks in batches
        for i in range(BATCH_SIZE, len(chunks), BATCH_SIZE):
            batch = chunks[i:i + BATCH_SIZE]
            vectorstore.add_documents(batch)
            batch_num = i // BATCH_SIZE + 1
            total_batches = -(-len(chunks) // BATCH_SIZE)
            print(f"  Batch {batch_num}/{total_batches}: {len(batch)} chunks stored")

        return vectorstore

    except PermissionError as e:
        print(f"\n[ERROR] Permission denied when writing to {CHROMA_DIR}")
        print(f"  Details: {e}")
        print("  Solution: Check folder permissions or run as administrator.")
        exit(1)
    except OSError as e:
        print(f"\n[ERROR] Disk I/O error when creating ChromaDB")
        print(f"  Details: {e}")
        print("  Solution: Check disk space and folder path exists.")
        exit(1)
    except Exception as e:
        print(f"\n[ERROR] Failed to create vectorstore")
        print(f"  Details: {e}")
        print("  Solution: Check logs above for embedding model download issues.")
        exit(1)


# --- MAIN ---

if __name__ == "__main__":
    """
    Main ingestion pipeline execution.

    Pipeline stages:
    1. Load: Read files from 3 source directories
    2. Chunk: Split documents using type-specific strategies
    3. Embed & Store: Convert to vectors and save to ChromaDB
    """
    print("=" * 55)
    print("  QA-AI-Hub -- Ingestion Pipeline")
    print("=" * 55)

    # --- STAGE 1: LOAD DOCUMENTS ---
    print("\n[STEP 1] Loading documents ...")

    # Load C# source code files recursively
    print("\n  [1_code] C# source files:")
    code_docs = load_code_files(CODE_DIR)

    # Load ticket .txt files (flat directory)
    print("\n  [2_tickets] Ticket files:")
    ticket_docs = load_txt_files(TICKETS_DIR, source_type='ticket')

    # Load documentation files from 3_docs (.txt, .docx, .xlsx)
    print("\n  [3_docs] Document files:")
    doc_txt_files = load_txt_files(DOCS_DIR, source_type='document')
    doc_docx_files = load_docx_files(DOCS_DIR, source_type='document')
    doc_xlsx_files = load_xlsx_files(DOCS_DIR, source_type='document')
    doc_docs = doc_txt_files + doc_docx_files + doc_xlsx_files

    # Combine all loaded documents
    all_docs = code_docs + ticket_docs + doc_docs

    # Print summary statistics
    print(f"\n  Summary:")
    print(f"    Code files      : {len(code_docs)}")
    print(f"    Ticket files    : {len(ticket_docs)}")
    print(f"    Document files  : {len(doc_docs)} (.txt: {len(doc_txt_files)}, .docx: {len(doc_docx_files)}, .xlsx: {len(doc_xlsx_files)})")
    print(f"    TOTAL           : {len(all_docs)}")

    # Exit if no documents were loaded (likely path issue)
    if not all_docs:
        print("\n[ERROR] No documents loaded. Check folder paths.")
        exit(1)

    # --- STAGE 2: CHUNK DOCUMENTS ---
    print("\n[STEP 2] Chunking ...")
    chunks = chunk_documents(all_docs)
    print(f"  Total chunks: {len(chunks)}")

    # Validate chunks are not empty
    if not chunks:
        print("\n[ERROR] No chunks created from documents.")
        print("  Possible causes:")
        print("    - All documents are too short (below chunk size threshold)")
        print("    - Chunking configuration may be incorrect")
        print("    - Documents may contain only whitespace")
        exit(1)

    # Show sample chunks from each source type for verification
    seen_types = set()
    print("\n  Sample chunks:")
    for chunk in chunks:
        t = chunk.metadata.get('source_type')
        # Only show one sample per source type
        if t not in seen_types:
            seen_types.add(t)
            print(f"\n    [{t.upper()}] {chunk.metadata.get('file_name')}")
            print(f"    Preview: {chunk.page_content[:150].strip()} ...")

    # --- STAGE 3: EMBED & STORE ---
    print("\n[STEP 3] Embedding & storing to ChromaDB ...")
    build_vectorstore(chunks)

    # Success message with next steps
    print(f"\n[DONE] {len(chunks)} chunks indexed -> {CHROMA_DIR}")
    print("  Next step: streamlit run app.py")