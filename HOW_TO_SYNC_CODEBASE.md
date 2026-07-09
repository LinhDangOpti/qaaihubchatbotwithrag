# How to Sync Large Codebase

## 🎯 Problem

You have a large Ericsson codebase with multiple projects:
```
Ericsson.Core/
Ericsson.Application/
Ericsson.GstSearch/
Ericsson.Website/
... (11 projects total)
```

**Question:** Should you copy everything or filter first?

---

## ✅ RECOMMENDED: Smart Sync with Filtering

### **Why Filter?**

❌ **Don't copy these (noise for RAG):**
- `bin/`, `obj/` - Build artifacts
- `node_modules/`, `packages/` - Dependencies (already documented elsewhere)
- `.git/`, `.vs/` - Version control & IDE files
- `TestResults/`, `coverage/` - Test outputs

✅ **Only copy these (useful for RAG):**
- `*.cs` - C# source code
- `*.csproj`, `*.sln` - Project files
- `*.config`, `*.json` - Configuration
- `*.md`, `*.txt` - Documentation

---

## 🚀 Method 1: Auto Sync Script (Recommended)

### **Step 1: Update Source Path**

Edit the script for your OS:

**Windows (PowerShell):**
```powershell
# Edit: scripts/sync_codebase.ps1
$SOURCE_DIR = "E:\Projects\Ericsson\src"  # <-- UPDATE THIS
```

**Linux/Mac (Bash):**
```bash
# Edit: scripts/sync_codebase.sh
SOURCE_DIR="E:/Projects/Ericsson/src"  # <-- UPDATE THIS
```

### **Step 2: Run Sync**

**Windows:**
```powershell
.\scripts\sync_codebase.ps1
```

**Linux/Mac:**
```bash
bash scripts/sync_codebase.sh
```

### **Step 3: Review & Confirm**

Script will show:
- Number of files found
- Preview of first 20 files
- Prompt to confirm

Type `y` to proceed.

### **Step 4: Ingest**

```bash
python src/ingest.py
```

---

## 🔧 Method 2: Manual Copy with Robocopy (Windows)

```cmd
robocopy "E:\Projects\Ericsson\src" ".\data\1_code" ^
    *.cs *.csproj *.sln *.config *.json *.md *.txt ^
    /S ^
    /XD bin obj node_modules packages .git .vs TestResults coverage
```

**Flags explained:**
- `/S` - Copy subdirectories (except empty)
- `/XD` - Exclude directories

---

## 🔧 Method 3: Manual with rsync (Linux/Mac)

```bash
rsync -av \
    --exclude='bin' --exclude='obj' \
    --exclude='node_modules' --exclude='packages' \
    --exclude='.git' --exclude='.vs' \
    --include='*.cs' --include='*.csproj' \
    --include='*.sln' --include='*.md' \
    --include='*/' --exclude='*' \
    /path/to/source/ ./data/1_code/
```

---

## 📊 Expected Results

### **Before Filtering (if copy all):**
```
Size: ~2-5 GB (with bin, obj, packages)
Files: ~50,000+ (mostly noise)
Chunks: ~10,000+ (poor quality)
```

### **After Filtering (smart sync):**
```
Size: ~50-200 MB (source only)
Files: ~500-2,000 (relevant code)
Chunks: ~1,000-3,000 (high quality)
```

---

## 🎯 Best Practices

### **1. Selective Project Sync**

If you only care about certain projects:

```powershell
# Only sync specific projects
$PROJECTS = @(
    "Ericsson.Core",
    "Ericsson.Application",
    "Ericsson.GstSearch"
)

foreach ($proj in $PROJECTS) {
    Copy-Item "E:\Projects\$proj" ".\data\1_code\$proj" -Recurse -Force
}
```

### **2. Incremental Updates**

After initial sync, use `rsync` or `robocopy` with update flags:

```cmd
# Only copy newer files
robocopy ... /MIR /XO
```

### **3. Monitor Chunk Counts**

After ingestion, check stats:

```bash
python check_chroma_simple.py
```

**Red flags:**
- Average chunk size < 200 chars → too fragmented
- Total chunks > 10,000 → too much noise
- Large files (>50KB) split into 50+ chunks → chunking issue

---

## ⚠️ Common Pitfalls

### **Pitfall 1: Copy bin/obj folders**
```
❌ Result: 10,000 DLL/PDB files indexed
✅ Solution: Exclude bin, obj in sync script
```

### **Pitfall 2: Copy node_modules**
```
❌ Result: 50,000 JS library files indexed
✅ Solution: Exclude node_modules
```

### **Pitfall 3: Copy without review**
```
❌ Result: Sensitive config files (passwords, keys) indexed
✅ Solution: Review .config, .json files before ingesting
```

---

## 🔄 Update Workflow

When source code changes:

**Option A: Re-sync Everything**
```bash
# Clear old data
rm -rf ./data/1_code/*

# Sync fresh copy
.\scripts\sync_codebase.ps1

# Re-ingest
python src/ingest.py
```

**Option B: Incremental Sync (Faster)**
```bash
# Only copy changed files
rsync -av --update ... 

# Re-ingest (ChromaDB will update)
python src/ingest.py
```

---

## 💡 Alternative: Point Directly (No Copy)

If source code location is stable, modify `ingest.py`:

```python
# In src/ingest.py
CODE_DIR = "E:/Projects/Ericsson/src"  # Point directly
```

**Pros:**
- No disk duplication
- Always latest code

**Cons:**
- Not portable
- Source must be available during ingestion

---

## 📈 Size Estimation

For 11 Ericsson projects:

| Component | Estimated Count | Estimated Size |
|-----------|----------------|----------------|
| .cs files | ~1,500 files | ~50 MB |
| .csproj files | ~15 files | ~200 KB |
| .config/.json | ~30 files | ~500 KB |
| Chunks (after ingestion) | ~2,000 chunks | ~15 MB (ChromaDB) |

**Total disk usage:** ~70-100 MB (very manageable)

---

## ✅ Checklist

Before running sync:

- [ ] Updated `SOURCE_DIR` in sync script
- [ ] Reviewed exclude directories list
- [ ] Checked source path exists
- [ ] Have ~100 MB free disk space

After sync:

- [ ] Verified file count looks reasonable
- [ ] No bin/obj folders in data/1_code/
- [ ] No sensitive files (passwords, keys)
- [ ] Ready to run `python src/ingest.py`

---

**Questions?** Check the scripts in `./scripts/` folder.
