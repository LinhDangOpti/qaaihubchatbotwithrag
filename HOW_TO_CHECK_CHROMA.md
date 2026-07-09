# How to Check ChromaDB Statistics

## 📋 Quick Start

To check your ChromaDB statistics, run:

```bash
python check_chroma_simple.py
```

---

## 📊 What It Shows

The script provides comprehensive statistics about your indexed data:

### 1. **Total Chunks**
- Total number of document chunks indexed in ChromaDB

### 2. **Breakdown by Source Type**
- **CODE**: C# source files (`.cs`, `.csproj`)
- **TICKET**: Ticket text files
- **DOCUMENT**: Documentation text files

### 3. **Code Files Analysis**
- Top 10 C# files by chunk count
- Shows which files were split into most chunks

### 4. **Chunk Size Statistics**
- Average, median, min, max chunk sizes
- Helps verify chunking strategy is working correctly

### 5. **Storage Analysis**
- SQLite database size (metadata + text)
- Vector binary files (embeddings stored here)
- Total ChromaDB disk usage

### 6. **Vector Information**
- Embedding model details (all-MiniLM-L6-v2)
- Vector dimensions (384)
- Storage overhead from HNSW index

---

## ✅ Requirements

- **Python 3.7+** (with built-in `sqlite3` module)
- **ChromaDB must exist** (run `python src/ingest.py` first if not)

**No extra dependencies needed!** Uses only Python standard library.

---

## 📁 Output Example

```
======================================================================
  ChromaDB Statistics
======================================================================

[TOTAL CHUNKS] 137

[BREAKDOWN BY SOURCE TYPE]
----------------------------------------------------------------------
Type            Chunks     Percentage
----------------------------------------------------------------------
CODE            111         81.0%
TICKET          24          17.5%
DOCUMENT        2            1.5%

[CODE FILES - TOP 10 BY CHUNK COUNT]
----------------------------------------------------------------------
File Name                                          Chunks    
----------------------------------------------------------------------
GstSearchProvider.cs                               44        
SearchResponse.cs                                  18        
ClickTrackController.cs                            17        
...

[CHUNK SIZE STATISTICS]
----------------------------------------------------------------------
  Average:      388 characters
  Median:       402 characters
  Min:           16 characters
  Max:          593 characters

[STORAGE ANALYSIS]
----------------------------------------------------------------------
  SQLite database:    1,122,304 bytes (  1.07 MB)
  data_level0.bin         1,676,000 bytes (  1.60 MB) <-- VECTORS HERE
  TOTAL                   2,802,404 bytes (  2.67 MB)
```

---

## 🔍 Interpreting Results

### Average Chunk Size
- **CODE**: Should be ~6000 chars with current config
- **TICKET**: Full ticket (no splitting)
- **DOCUMENT**: Should be ~1000 chars with current config

⚠️ If average is much smaller (~400 chars), the chunking config may be outdated.

### Vector Storage
- **Expected overhead**: 6-10x (HNSW index + metadata)
- **data_level0.bin**: This is where 384-dim vectors are stored in binary format

### Top Files by Chunks
- Large files (16KB+) will be split into multiple chunks
- Small files (<6KB) should be 1-2 chunks

---

## 🚨 Troubleshooting

### Error: "ChromaDB not found"
```bash
python src/ingest.py
```
Run ingestion first to create the database.

### Error: "No module named 'sqlite3'"
Your Python installation is missing the built-in sqlite3 module. Reinstall Python with sqlite3 support.

---

## 📝 Related Commands

```bash
# Re-index from scratch
python src/ingest.py

# Query the RAG system
streamlit run app.py

# Check vector database location
ls -lh ./chroma_db/
```

---

## 💡 Tips

- Run this script **after each ingestion** to verify chunk counts
- Compare chunk sizes before/after changing chunking config
- Monitor storage size as dataset grows
- Check if large files are being chunked appropriately

---

**Location:** `E:\Ericsson_QA_Hub_AI\check_chroma_simple.py`
