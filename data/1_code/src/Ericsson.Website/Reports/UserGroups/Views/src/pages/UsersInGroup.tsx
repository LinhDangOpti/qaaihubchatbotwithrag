import { useState, useEffect } from "react";
import { useNavigate, useLocation } from "react-router-dom";
import UserDataTable from "../components/UserDataTable";
import { getUsersInGroupAsync } from "../GroupReportApi";
import LoadingIcon from "../components/Spinner";
import { NextPage } from "../components/NextPage";
import DataTableHeader from "../components/DataTableHeader";
import * as React from "react";

export default function UsersInGroup() {
  const navigate = useNavigate();
  const state = useLocation().state;

  const [users, setUsers] = useState([]);
  const [totalRecords, setTotalRecords] = useState("");
  const [isLoading, setIsLoading] = useState(true);
  const [skipToken, setSkipToken] = useState("");
  const [haveNextPage, setHaveNextPage] = useState(false);
  const [havePreviousPage, setHavePreviousPage] = useState(false);
  const [currentPage, setCurrentPage] = useState(0);
  const [searchText, setSearchText] = useState("");
  const [currentQueryUser, setCurrentQueryUser] = useState("");

  useEffect(() => {
    let previousFilter = "";
    if (state && state.searchUser) {
      setSearchText(state.searchUser);
      previousFilter = state.searchUser;
    }

    getUsersInGroupDataAsync(null, 0, previousFilter);
  }, []);

  async function getUsersInGroupDataAsync(
    skipToken?: string,
    pageNo?: number,
    searchQuery?: string
  ) {
    try {
      setIsLoading(true);
      const response = await getUsersInGroupAsync(
        state.group.id,
        skipToken,
        pageNo,
        searchQuery
      );

      if (response.isSuccess != undefined) {
        console.log(response.message);
      } else {
        if (response && response.users) {
          //populate users to table
          setUsers(response.users);

          //set total records
          if (response.totalRecord != null)
            setTotalRecords(response.totalRecord.toLocaleString());

            const totalPages = Math.ceil(response.totalRecord / response.pageSize);
            //store skipToken's value
            setHaveNextPage(pageNo + 1 < totalPages)

            //set current page
            setCurrentPage(response.currentPage);

            //set visibility to previous page button
            setHavePreviousPage(pageNo > 0);

          //When user click next & previous button, in case they change value of search textbox. It get next result of new search value and show error data.
          //To handle it, we need to store current query to execute next & previous page correctly
          if (response.filter) {
            setCurrentQueryUser(response.filter);
          } else {
            setCurrentQueryUser("");
          }

          //set visibility to previous page button
        }
      }
    } catch (error) {
      console.error(error);
    } finally {
      setIsLoading(false);
    }
  }

  function handleNextPageClick() {
    getUsersInGroupDataAsync(skipToken, currentPage + 1, getSearchUserQuery());
  }

  function handlePreviousPageClick() {
    const previousPageNo = currentPage > 1 ? currentPage - 1 : 0;
    getUsersInGroupDataAsync(skipToken, previousPageNo, getSearchUserQuery());
  }

  function navigateToGroupList() {
    navigate("/", {
      state: { searchGroup: state.searchGroup },
    });
  }

  function handleSearch() {
    getUsersInGroupDataAsync(null, 0, searchText);
  }

  function handleReset() {
    setSearchText("");
    getUsersInGroupDataAsync(null, 0);
  }

  function handleSearchTextChange(event: React.ChangeEvent<HTMLInputElement>) {
    setSearchText(event.target.value);
  }

  function getSearchUserQuery(): string {
    return currentQueryUser != searchText ? currentQueryUser : searchText;
  }

  return (
    <>
      {isLoading && <LoadingIcon />}
      <DataTableHeader
        title={`View Users in Group '${state.group.displayName}'`}
        totalRecords={totalRecords}
      />
      <div className="row mb-3">
        <div className="col">
          <NextPage
            handleNextPageClick={handleNextPageClick}
            handlePreviousPageClick={handlePreviousPageClick}
            haveNextPage={haveNextPage}
            havePreviousPage={havePreviousPage}
          />
        </div>
        <div className="col">
          <input
            type="text"
            className="form-control me-3"
            placeholder="Search by name"
            onChange={handleSearchTextChange}
            value={searchText}
          />
          <button
            type="button"
            className="btn btn-primary me-3"
            onClick={handleSearch}
          >
            Search
          </button>
          <button
            type="button"
            className="btn btn-secondary me-3"
            onClick={handleReset}
          >
            Reset
          </button>
          <button
            type="button"
            className="btn btn-outline-secondary text-nowrap"
            onClick={navigateToGroupList}
          >
            Back to group list
          </button>
        </div>
      </div>
      <UserDataTable
        data={users}
        group={state.group}
        searchGroup={state.searchGroup}
        searchUser={searchText}
      />
      <div className="row mb-3">
        <div className="col">
          <NextPage
            handleNextPageClick={handleNextPageClick}
            handlePreviousPageClick={handlePreviousPageClick}
            haveNextPage={haveNextPage}
            havePreviousPage={havePreviousPage}
          />
        </div>
      </div>
    </>
  );
}
