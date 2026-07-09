import { useState, useEffect } from "react";

export default function GroupSearch({
  getGroupDataAsync,
  handleSearchTextOnChange,
  data,
}: {
  getGroupDataAsync: (
    skipToken?: string,
    query?: string,
    pageNo?: number
  ) => Promise<void>;
  handleSearchTextOnChange: (value: string) => void;
  data: string;
}) {
  const [searchText, setSearchText] = useState("");

  function handleSearch() {
    let query = searchText;

    if (!searchText && data) {
      query = data;
    }

    getGroupDataAsync(null, query, 0);
  }

  function handleSearchTextChange(event: React.ChangeEvent<HTMLInputElement>) {
    setSearchText(event.target.value);
    handleSearchTextOnChange(event.target.value);
  }

  function handleReset() {
    setSearchText("");
    handleSearchTextOnChange("");
    getGroupDataAsync(null, null, 0);
  }

  return (
    <>
      <input
        type="text"
        className="form-control me-3"
        placeholder="Search by name"
        value={data}
        onChange={handleSearchTextChange}
      />
      <button
        type="button"
        className="btn btn-primary me-3"
        onClick={handleSearch}
      >
        Search
      </button>
      <button type="button" className="btn btn-secondary" onClick={handleReset}>
        Reset
      </button>
    </>
  );
}
