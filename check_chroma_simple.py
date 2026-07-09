"""
ChromaDB Statistics Checker
============================
Shows statistics about indexed chunks in ChromaDB without needing extra dependencies.

USAGE:
    python check_chroma_simple.py

REQUIREMENTS:
    - Python 3.7+ (with built-in sqlite3 module)
    - ChromaDB must exist (run 'python src/ingest.py' first)

OUTPUT:
    - Total chunks indexed
    - Breakdown by source type (code/ticket/document)
    - File-level breakdown for code files
    - Storage size analysis
    - Chunk size statistics
"""

import sqlite3
import os

CHROMA_DB_PATH = "./chroma_db/chroma.sqlite3"

def main():
    print("=" * 70)
    print("  ChromaDB Statistics")
    print("=" * 70)

    # Check if database exists
    if not os.path.exists(CHROMA_DB_PATH):
        print(f"\n[ERROR] ChromaDB not found at: {CHROMA_DB_PATH}")
        print("   Run 'python src/ingest.py' first to create the database.")
        exit(1)

    conn = sqlite3.connect(CHROMA_DB_PATH)
    cursor = conn.cursor()

    # ========== TOTAL CHUNKS ==========
    cursor.execute("SELECT COUNT(*) FROM embeddings")
    total_chunks = cursor.fetchone()[0]
    print(f"\n[TOTAL CHUNKS] {total_chunks:,}")

    # ========== BREAKDOWN BY SOURCE TYPE ==========
    cursor.execute("""
        SELECT string_value, COUNT(*) as count
        FROM embedding_metadata
        WHERE key = 'source_type'
        GROUP BY string_value
        ORDER BY count DESC
    """)
    source_types = cursor.fetchall()

    print(f"\n[BREAKDOWN BY SOURCE TYPE]")
    print("-" * 70)
    print(f"{'Type':<15} {'Chunks':<10} {'Percentage'}")
    print("-" * 70)
    for src_type, count in source_types:
        percentage = (count / total_chunks) * 100
        print(f"{src_type.upper():<15} {count:<10} {percentage:>5.1f}%")

    # ========== CODE FILES BREAKDOWN ==========
    cursor.execute("""
        SELECT string_value, COUNT(*) as count
        FROM embedding_metadata
        WHERE key = 'file_name' AND string_value LIKE '%.cs'
        GROUP BY string_value
        ORDER BY count DESC
    """)
    code_files = cursor.fetchall()

    if code_files:
        print(f"\n[CODE FILES - TOP 10 BY CHUNK COUNT]")
        print("-" * 70)
        print(f"{'File Name':<50} {'Chunks':<10}")
        print("-" * 70)
        for i, (file_name, count) in enumerate(code_files[:10]):
            print(f"{file_name:<50} {count:<10}")

    # ========== CHUNK SIZE STATISTICS ==========
    cursor.execute("SELECT c0 FROM embedding_fulltext_search_content")
    chunk_contents = [row[0] if row[0] else '' for row in cursor.fetchall()]
    chunk_sizes = [len(c) for c in chunk_contents]

    if chunk_sizes:
        avg_size = sum(chunk_sizes) / len(chunk_sizes)
        min_size = min(chunk_sizes)
        max_size = max(chunk_sizes)
        median_size = sorted(chunk_sizes)[len(chunk_sizes) // 2]

        print(f"\n[CHUNK SIZE STATISTICS]")
        print("-" * 70)
        print(f"  Average: {avg_size:>8.0f} characters")
        print(f"  Median:  {median_size:>8,} characters")
        print(f"  Min:     {min_size:>8,} characters")
        print(f"  Max:     {max_size:>8,} characters")

    # ========== STORAGE ANALYSIS ==========
    db_size = os.path.getsize(CHROMA_DB_PATH)
    print(f"\n[STORAGE ANALYSIS]")
    print("-" * 70)
    print(f"  SQLite database: {db_size:>12,} bytes ({db_size/1024/1024:>6.2f} MB)")

    # Check vector binary files
    vector_dir = "./chroma_db"
    if os.path.exists(vector_dir):
        total_size = 0
        bin_files = []
        for root, dirs, files in os.walk(vector_dir):
            for file in files:
                file_path = os.path.join(root, file)
                file_size = os.path.getsize(file_path)
                total_size += file_size
                if file.endswith('.bin'):
                    bin_files.append((file, file_size))

        # Show binary files (vectors stored here)
        for file, size in bin_files:
            marker = " <-- VECTORS HERE" if file == "data_level0.bin" else ""
            print(f"  {file:<20} {size:>12,} bytes ({size/1024/1024:>6.2f} MB){marker}")

        print(f"  {'-' * 70}")
        print(f"  {'TOTAL':<20} {total_size:>12,} bytes ({total_size/1024/1024:>6.2f} MB)")

    # ========== VECTOR MATH ==========
    print(f"\n[VECTOR INFORMATION]")
    print("-" * 70)
    print(f"  Model: all-MiniLM-L6-v2")
    print(f"  Dimensions: 384")
    print(f"  Total vectors: {total_chunks:,}")
    expected_size = total_chunks * 384 * 4  # 384 dims × 4 bytes (float32)
    print(f"  Expected size: {expected_size:,} bytes ({expected_size/1024/1024:.2f} MB)")
    actual_vector_size = next((size for file, size in bin_files if file == "data_level0.bin"), 0)
    overhead = (actual_vector_size / expected_size) if expected_size > 0 else 0
    print(f"  Actual size: {actual_vector_size:,} bytes ({actual_vector_size/1024/1024:.2f} MB)")
    print(f"  Overhead: {overhead:.1f}x (HNSW index structure)")

    conn.close()

    print("\n" + "=" * 70)
    print("[COMPLETE] ChromaDB analysis finished successfully!")
    print("=" * 70)

if __name__ == "__main__":
    main()
