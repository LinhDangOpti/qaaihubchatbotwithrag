# Document Ingestion Guide

## Overview

Pipeline ingestion hiện hỗ trợ **3 loại files**:
- **Code** (`.cs`, `.csproj`, `.md`) → recursive từ `data/1_code/`
- **Tickets** (`.txt`) → từ `data/2_tickets/`
- **Documents** (`.txt`, `.docx`, `.xlsx`) → recursive từ `data/3_docs/`

## Document Format Support

### .docx (Word Documents)
- Extracts text từ paragraphs, tables, shapes
- Xử lý special characters & formatting
- Example: `data/3_docs/How to create ETR pages.docx`

### .xlsx (Excel Spreadsheets)
- Tất cả sheets được extract theo thứ tự
- Cells được join với `|` separator
- Example: `data/3_docs/Cleanup_Qbank_media.xlsx`

### .txt (Plain Text)
- Tương tự như ticket files
- Hữu ích cho documentation plain text

## Two Pipelines

### 1. Full Ingest (`src/ingest.py`)
**Khi nào dùng:** First time setup hoặc rebuild toàn bộ knowledge base

```bash
python src/ingest.py
```

**Output:**
- Loads ALL files (code + tickets + documents)
- Chunks theo type (code: semantic, docs: 1000 chars, tickets: whole)
- Embeds 3439 chunks (2008 code + 556 tickets + 32 docs) vào ChromaDB
- Overwrite toàn bộ collection

**Time:** ~2-3 minutes

---

### 2. Incremental Ingest (`src/ingest_incremental.py`)
**Khi nào dùng:** Sau khi thêm file mới vào `3_docs/` hoặc code/ticket thay đổi

```bash
python src/ingest_incremental.py
```

**Hoạt động:**
1. **Detect changes:**
   - Code: Via `git diff ORIG_HEAD..HEAD` (từ `git pull`)
   - Documents: Via file mtime + hash (`.sync_metadata.json`)

2. **Load changed files only** → Faster than full ingest

3. **Delete old chunks** từ ChromaDB
   - Removes stale vectors khi file bị sửa

4. **Add new chunks** → Update vector database

5. **Track metadata** → Ghi lại mtime + hash

**Time:** ~30 seconds (depends on file size)

---

## Workflow

### Scenario 1: Thêm document mới

```bash
# 1. Copy file vào data/3_docs/ (hoặc subfolder nếu cần organize)
cp "new_doc.docx" data/3_docs/

# 2. Run incremental ingest
python src/ingest_incremental.py

# 3. Search sẽ trả về kết quả từ new_doc.docx
```

### Scenario 2: Cập nhật document hiện có

```bash
# 1. Edit file
# (e.g., data/3_docs/start/How to create ETR pages.docx)

# 2. Run incremental - tự detect change via mtime
python src/ingest_incremental.py

# 3. Old chunks bị delete, new chunks được add
```

### Scenario 3: Rebuild từ đầu

```bash
# Full ingest (nếu cần clean rebuild)
python src/ingest.py

# Hoặc manual clean ChromaDB:
rm -rf chroma_db/
python src/ingest.py
```

---

## Metadata Tracking (`data/.sync_metadata.json`)

File này tracks:
```json
{
  "last_sync": "2026-06-17T10:48:30.123456",
  "files_processed": 32,
  "chunks_processed": 155,
  "files": {
    "./data/3_docs\\document.docx": {
      "mtime": 1781661546.220701,          // File modification time
      "hash": "fd37b02b6fcf6fde6d60b499...", // MD5 checksum
      "synced_at": "2026-06-17T10:48:26..."  // When last synced
    }
  }
}
```

**Mục đích:**
- Detect file changes **without git** (perfect cho `.docx`/`.xlsx`)
- Compare mtime để phát hiện edits
- Verify changes bằng hash (để tránh false positives)

---

## Chunking Strategy

Mỗi loại file có chunking strategy khác nhau để preserve semantic context:

### Code Files
- **Chunk size:** 6000 chars
- **Overlap:** 400 chars
- **Separators:** namespace → class → method → properties → statements
- **Logic:** Giữ method context trong 1-2 chunks

### Documents
- **Chunk size:** 1000 chars
- **Overlap:** 100 chars
- **Separators:** paragraphs → sentences → words
- **Logic:** Balanced context vs granularity

### Tickets
- **Chunk size:** Entire ticket (no split)
- **Logic:** Ticket đã small enough, keep full context

---

## Current Stats (as of 2026-06-17)

| Type | Files | Chunks | Size |
|------|-------|--------|------|
| Code | 2008 | 2900 | C# source + docs |
| Tickets | 556 | 556 | Azure DevOps tickets |
| Documents | 32 | 155 | docx (29) + xlsx (3) |
| **TOTAL** | **2596** | **3439** | ~100MB raw, ~20MB ChromaDB |

---

## Troubleshooting

### Q: Document not showing in search results?
**A:** Run incremental ingest - might not be tracked yet:
```bash
python src/ingest_incremental.py
```

### Q: Old version of document still in results?
**A:** Incremental should auto-delete old chunks. If not:
```bash
# Manual clean & rebuild
rm -rf chroma_db/
python src/ingest.py
```

### Q: `.docx` extraction looks weird?
**A:** Check if file is corrupted:
```python
from docx import Document as DocxDocument
doc = DocxDocument("path/to/file.docx")
print([p.text for p in doc.paragraphs[:10]])
```

### Q: How to exclude certain files?
**A:** Rename with prefix (e.g., `_ARCHIVE_old_doc.docx`) and:
- Update loaders to skip `_ARCHIVE_*` files
- OR manually delete from `.sync_metadata.json`

---

## Dependencies

Installed in `requirements.txt`:
```
python-docx==0.8.11    # .docx parsing
openpyxl==3.1.5        # .xlsx parsing
```

Check if installed:
```bash
pip list | grep -E "python-docx|openpyxl"
```

---

## Next Steps

- ✅ Set up incremental document ingestion
- 📝 Run `ingest_incremental.py` after adding new docs
- 🔍 Query via Streamlit app (`streamlit run app.py`)
- 📊 Monitor metadata file for sync history

