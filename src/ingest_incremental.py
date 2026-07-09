"""
INCREMENTAL INGESTION PIPELINE
Only process changed/new files based on file modification time (mtime)
Supports:
- 1_code  : C# files (detected by git diff)
- 3_docs  : .txt, .docx, .xlsx files (tracked by mtime)

Run: python src/ingest_incremental.py
"""

import os
import json
import subprocess
import hashlib
from datetime import datetime
from dotenv import load_dotenv
import re
from langchain_community.document_loaders import TextLoader
from langchain_community.embeddings import SentenceTransformerEmbeddings
from langchain_community.vectorstores import Chroma
from langchain.text_splitter import RecursiveCharacterTextSplitter
from langchain.schema import Document
from docx import Document as DocxDocument
from openpyxl import load_workbook

load_dotenv()

# Config
CHROMA_DIR = os.getenv("CHROMA_PERSIST_DIR", "./chroma_db")
COLLECTION = os.getenv("CHROMA_COLLECTION", "qa_hub_poc")
CODE_DIR = "./data/1_code"
DOCS_DIR = "./data/3_docs"
METADATA_FILE = "./data/.sync_metadata.json"

# Splitter for documents (.txt, .docx, .xlsx) — code uses semantic parser instead
_DOC_SPLITTER = RecursiveCharacterTextSplitter(
    chunk_size=1000,
    chunk_overlap=150,
    separators=["\n\n", "\n", " ", ""]
)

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
    r'(?:[^\n(=;]+?\s)?'
    r'(?P<name>[A-Za-z_~]\w*)\s*'
    r'(?:<[^(>]*>)?\s*\(',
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

        paren_open = match.end() - 1
        paren_close = _find_matching_paren(class_content, paren_open)
        if paren_close == -1:
            continue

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
            method_content = class_content[match.start():semicolon_pos + 1]
            method_spans.append((match.start(), semicolon_pos + 1, method_name, method_content))

    if not method_spans:
        return []

    chunks = []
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
            chunks.append(Document(
                page_content=type_content,
                metadata={**base_meta, 'class_name': type_name, 'chunk_type': 'class'}
            ))

    return chunks if chunks else [doc]


def to_posix_path(path: str) -> str:
    """Normalize path separators for stable metadata matching across platforms."""
    return path.replace("\\", "/")


# --- FILE TRACKING ---

def load_sync_metadata():
    """Load file tracking metadata from disk"""
    if os.path.exists(METADATA_FILE):
        try:
            with open(METADATA_FILE, 'r') as f:
                return json.load(f)
        except:
            pass
    return {}


def save_sync_metadata(metadata):
    """Save file tracking metadata to disk"""
    os.makedirs(os.path.dirname(METADATA_FILE), exist_ok=True)
    with open(METADATA_FILE, 'w') as f:
        json.dump(metadata, f, indent=2)


def get_file_hash(path: str) -> str:
    """Compute file hash for change detection"""
    try:
        with open(path, 'rb') as f:
            return hashlib.md5(f.read()).hexdigest()
    except:
        return None


def has_file_changed(path: str, old_record: dict) -> bool:
    """Check if file has been modified since last sync"""
    if not old_record:
        return True  # New file
    
    try:
        current_mtime = os.path.getmtime(path)
        old_mtime = old_record.get('mtime', 0)
        
        # If mtime changed, recheck with hash to be sure
        if current_mtime != old_mtime:
            current_hash = get_file_hash(path)
            old_hash = old_record.get('hash')
            return current_hash != old_hash
        
        return False
    except:
        return True


def get_changed_code_files():
    """Get list of .cs files changed by the last git pull (ORIG_HEAD..HEAD)"""
    abs_code_dir = os.path.abspath(CODE_DIR)

    # ORIG_HEAD is set by git pull — points to commit before the pull
    result = subprocess.run(
        ["git", "diff", "--name-only", "ORIG_HEAD", "HEAD"],
        capture_output=True, text=True, cwd=abs_code_dir
    )

    changed = result.stdout.strip().split('\n') if result.stdout.strip() else []

    # Filter to C# files
    extensions = ['.cs', '.csproj']
    filtered = [f for f in changed if any(f.endswith(ext) for ext in extensions)]

    return filtered


def get_changed_doc_files():
    """Get list of .txt/.docx/.xlsx files changed in 3_docs (recursive) since last sync"""
    metadata = load_sync_metadata()
    file_records = metadata.get('files', {})
    
    changed = []
    
    if not os.path.exists(DOCS_DIR):
        return changed

    # Scan all supported document files recursively
    extensions = ['.txt', '.docx', '.xlsx']
    
    for root, dirs, files in os.walk(DOCS_DIR):
        for fname in files:
            if not any(fname.endswith(ext) for ext in extensions):
                continue
            
            path = os.path.join(root, fname)
            old_record = file_records.get(path, {})
            
            if has_file_changed(path, old_record):
                changed.append((path, fname))
    
    return changed


# --- FILE LOADERS ---

def load_code_file(file_path):
    """Load single C# file as Document"""
    full_path = os.path.join(CODE_DIR, file_path)

    try:
        loader = TextLoader(full_path, encoding='utf-8')
        docs = loader.load()
    except UnicodeDecodeError:
        loader = TextLoader(full_path, encoding='latin-1')
        docs = loader.load()

    for doc in docs:
        doc.metadata.update({
            'source_type'   : 'code',
            'file_name'     : os.path.basename(file_path),
            'file_path'     : to_posix_path(file_path),
            'language'      : 'csharp',
            'file_mtime_iso': datetime.fromtimestamp(os.path.getmtime(full_path)).isoformat(),
            'ingested_at'   : datetime.now().isoformat()
        })

    return docs


def load_txt_file(path: str, fname: str):
    """Load single .txt file"""
    try:
        loader = TextLoader(path, encoding='utf-8')
        docs = loader.load()
    except UnicodeDecodeError:
        loader = TextLoader(path, encoding='latin-1')
        docs = loader.load()

    for doc in docs:
        doc.metadata.update({
            'source_type'   : 'document',
            'file_name'     : fname,
            'file_path'     : to_posix_path(path),
            'file_format'   : 'txt',
            'file_mtime_iso': datetime.fromtimestamp(os.path.getmtime(path)).isoformat(),
            'ingested_at'   : datetime.now().isoformat()
        })

    return docs


def load_docx_file(path: str, fname: str):
    """Load single .docx file"""
    try:
        docx_doc = DocxDocument(path)
        
        text_content = []
        for para in docx_doc.paragraphs:
            if para.text.strip():
                text_content.append(para.text)
        
        for table in docx_doc.tables:
            for row in table.rows:
                row_text = [cell.text for cell in row.cells]
                text_content.append(" | ".join(row_text))
        
        combined_text = "\n".join(text_content)

        if not combined_text.strip():
            return []

        doc = Document(
            page_content=combined_text,
            metadata={
                'source_type'   : 'document',
                'file_name'     : fname,
                'file_path'     : to_posix_path(path),
                'file_format'   : 'docx',
                'file_mtime_iso': datetime.fromtimestamp(os.path.getmtime(path)).isoformat(),
                'ingested_at'   : datetime.now().isoformat()
            }
        )

        return [doc]

    except Exception as e:
        print(f"  [ERROR] Failed to load {fname}: {e}")
        return []


def load_xlsx_file(path: str, fname: str):
    """Load single .xlsx file"""
    try:
        wb = load_workbook(path)
        text_content = []

        for sheet_name in wb.sheetnames:
            ws = wb[sheet_name]
            
            text_content.append(f"Sheet: {sheet_name}")
            text_content.append("-" * 40)

            for row in ws.iter_rows(values_only=True):
                row_text = [str(cell) if cell is not None else "" for cell in row]
                row_str = " | ".join(row_text).strip()
                if row_str and row_str != "|":
                    text_content.append(row_str)

            text_content.append("")

        combined_text = "\n".join(text_content)

        if not combined_text.strip():
            return []

        doc = Document(
            page_content=combined_text,
            metadata={
                'source_type'   : 'document',
                'file_name'     : fname,
                'file_path'     : to_posix_path(path),
                'file_format'   : 'xlsx',
                'file_mtime_iso': datetime.fromtimestamp(os.path.getmtime(path)).isoformat(),
                'ingested_at'   : datetime.now().isoformat()
            }
        )

        return [doc]

    except Exception as e:
        print(f"  [ERROR] Failed to load {fname}: {e}")
        return []


# --- MAIN PIPELINE ---

def get_deleted_doc_files() -> list:
    """
    Return paths that were previously tracked in metadata but no longer exist on disk.
    These files were removed/renamed — their ChromaDB chunks should be purged.
    """
    metadata = load_sync_metadata()
    file_records = metadata.get('files', {})
    return [path for path in file_records if not os.path.exists(path)]


def main():
    print("=" * 55)
    print("  Incremental Ingestion Pipeline")
    print("=" * 55)

    metadata = load_sync_metadata()
    file_records = metadata.get('files', {})

    # --- DETECT CHANGES ---
    print("\n[STEP 1] Detecting changes...")
    
    changed_code  = get_changed_code_files()
    changed_docs  = get_changed_doc_files()
    deleted_files = get_deleted_doc_files()
    
    total_changed = len(changed_code) + len(changed_docs)
    
    if total_changed == 0 and not deleted_files:
        print("  No changes detected. Skipping ingestion.")
        return

    if deleted_files:
        print(f"  Deleted/removed files: {len(deleted_files)}")
        for p in deleted_files:
            print(f"    - {os.path.basename(p)}")

    print(f"  Code files changed: {len(changed_code)}")
    for f in changed_code[:5]:
        print(f"    - {f}")
    if len(changed_code) > 5:
        print(f"    ... and {len(changed_code) - 5} more")

    print(f"  Doc files changed:  {len(changed_docs)}")
    for path, fname in changed_docs[:5]:
        print(f"    - {fname}")
    if len(changed_docs) > 5:
        print(f"    ... and {len(changed_docs) - 5} more")

    # --- LOAD CHANGED FILES ---
    print(f"\n[STEP 2] Loading {total_changed} changed files...")
    all_docs = []

    # Load changed code files
    for fpath in changed_code:
        try:
            docs = load_code_file(fpath)
            all_docs.extend(docs)
            print(f"  [OK] Code: {fpath}")
        except Exception as e:
            print(f"  [SKIP] {fpath}: {e}")

    # Load changed doc files
    for path, fname in changed_docs:
        try:
            if fname.endswith('.txt'):
                docs = load_txt_file(path, fname)
            elif fname.endswith('.docx'):
                docs = load_docx_file(path, fname)
            elif fname.endswith('.xlsx'):
                docs = load_xlsx_file(path, fname)
            else:
                continue

            all_docs.extend(docs)
            print(f"  [OK] Document: {fname}")
        except Exception as e:
            print(f"  [SKIP] {fname}: {e}")

    if not all_docs and not deleted_files:
        print("  No valid documents loaded.")
        return

    # --- CHUNK ---
    print(f"\n[STEP 3] Chunking {len(all_docs)} documents...")
    chunks = []

    for doc in all_docs:
        source_type = doc.metadata.get('source_type')

        if source_type == 'code':
            # Code: parse C# and extract 1 chunk per class/method
            chunks.extend(chunk_csharp_by_class_and_method(doc))
        else:
            # Document: split into ~1000-char chunks for better similarity search
            chunks.extend(_DOC_SPLITTER.split_documents([doc]))

    print(f"  Total chunks: {len(chunks)}")

    # --- UPDATE CHROMADB ---
    print("\n[STEP 4] Updating ChromaDB...")
    embeddings = SentenceTransformerEmbeddings(model_name="all-MiniLM-L6-v2")

    vectorstore = Chroma(
        persist_directory=CHROMA_DIR,
        embedding_function=embeddings,
        collection_name=COLLECTION
    )

    # Delete old chunks for changed files
    all_delete_candidates = []

    for rel_path in changed_code:
        full_path = os.path.join(CODE_DIR, rel_path)
        all_delete_candidates.extend([
            rel_path,
            to_posix_path(rel_path),
            full_path,
            to_posix_path(full_path),
        ])

    for path, _ in changed_docs:
        all_delete_candidates.extend([
            path,
            to_posix_path(path),
        ])

    # Remove duplicates while preserving order
    seen = set()
    unique_delete_candidates = []
    for candidate in all_delete_candidates:
        if candidate not in seen:
            seen.add(candidate)
            unique_delete_candidates.append(candidate)

    for file_path in unique_delete_candidates:
        try:
            vectorstore._collection.delete(where={"file_path": file_path})
            print(f"  [DELETE] Old chunks for {os.path.basename(file_path)}")
        except:
            pass

    # Purge chunks for deleted/removed files
    for path in deleted_files:
        for variant in [path, to_posix_path(path)]:
            try:
                vectorstore._collection.delete(where={"file_path": variant})
                print(f"  [PURGE] Removed chunks for deleted: {os.path.basename(path)}")
            except:
                pass

    # Add new chunks
    if chunks:
        vectorstore.add_documents(chunks)
        print(f"  [ADD] {len(chunks)} new chunks")

    # --- UPDATE METADATA ---
    print("\n[STEP 5] Updating file metadata...")
    
    # Update records for code files
    for fpath in changed_code:
        full_path = os.path.join(CODE_DIR, fpath)
        try:
            file_records[full_path] = {
                'mtime': os.path.getmtime(full_path),
                'hash': get_file_hash(full_path),
                'synced_at': datetime.now().isoformat()
            }
            print(f"  [TRACK] {fpath}")
        except:
            pass

    # Update records for doc files
    for path, fname in changed_docs:
        try:
            file_records[path] = {
                'mtime': os.path.getmtime(path),
                'hash': get_file_hash(path),
                'synced_at': datetime.now().isoformat()
            }
            print(f"  [TRACK] {fname}")
        except:
            pass

    # Remove deleted files from tracking
    for path in deleted_files:
        file_records.pop(path, None)
        print(f"  [UNTRACK] {os.path.basename(path)}")

    # Save updated metadata
    metadata['files'] = file_records
    metadata['last_sync'] = datetime.now().isoformat()
    metadata['files_processed'] = total_changed
    metadata['chunks_processed'] = len(chunks)
    if deleted_files:
        metadata['files_deleted'] = len(deleted_files)
    
    save_sync_metadata(metadata)

    print(f"\n[DONE] Incremental sync completed")
    print(f"  Processed: {total_changed} files, {len(chunks)} chunks")
    if deleted_files:
        print(f"  Purged: {len(deleted_files)} removed files")
    print(f"  Metadata saved to: {METADATA_FILE}")


if __name__ == "__main__":
    main()
