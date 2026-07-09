import GroupDataTable from "../components/GroupDataTable";
import {
  getGroupsAsync,
  getTotalUsersAsync,
  getTotalGroupsAsync,
} from "../GroupReportApi";
import LoadingIcon from "../components/Spinner";
import { NextPage } from "../components/NextPage";
import GroupSearch from "../components/GroupSearch";
import DataTableHeader from "../components/DataTableHeader";
import { useLocation } from "react-router-dom";

import { useState, useEffect } from "react";

export default function Groups() {
  const state = useLocation().state;

  const [groups, setGroups] = useState([]);
  const [totalGroupRecords, setTotalGroupRecords] = useState("");
  const [groupCount, setGroupCount] = useState("");
  const [isLoading, setIsLoading] = useState(true);
  const [skipToken, setSkipToken] = useState("");
  const [haveNextPage, setHaveNextPage] = useState(false);
  const [havePreviousPage, setHavePreviousPage] = useState(false);
  const [filter, setFilter] = useState("");
  const [currentQuery, setCurrentQuery] = useState("");
  const [totalUsers, setTotalUsers] = useState(0);
  const [currentPage, setCurrentPage] = useState(0);

  useEffect(() => {
    //clear state when press F5
    window.history.replaceState({}, document.title);

    // When user click to 'Back to group list' in user page, get previous search query to filter
    let previousFilter = "";
    if (state && state.searchGroup) {
      setFilter(state.searchGroup);
      previousFilter = state.searchGroup;
    }

    getGroupDataAsync("", previousFilter, 0);
    getTotalNumberOfUsersAsync();
    getTotalNumberOfGroupsAsync();
  }, []);

  async function getGroupDataAsync(
    skipToken?: string,
    query?: string,
    pageNo?: number
  ) {
    try {
      setIsLoading(true);
      const response = await getGroupsAsync(skipToken, query, pageNo);

      if (response && response.groups) {
        //populate groups to table
        setGroups(response.groups);

        if (response.totalRecord != null)
          setGroupCount(response.totalRecord.toLocaleString());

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
          setCurrentQuery(response.filter);
        } else {
          setCurrentQuery("");
        }
      } else {
        //Do not show next page if no data returned
        setHaveNextPage(false);
      }
    } catch (error) {
      console.error(error);
    } finally {
      setIsLoading(false);
    }
  }

  async function getTotalNumberOfUsersAsync() {
    return getTotalUsersAsync().then((response) => {
      if (response) {
        setTotalUsers(response.totalRecord);
      }
    });
  }

  async function getTotalNumberOfGroupsAsync() {
    return getTotalGroupsAsync().then((response) => {
      if (response) {
        setTotalGroupRecords(response.totalRecord.toLocaleString());
      }
    });
  }

  function handleNextPageClick() {
    getGroupDataAsync(skipToken, getSearchQuery(), currentPage + 1);
  }

  function handlePreviousPageClick() {
    const previousPageNo = currentPage > 1 ? currentPage - 1 : 0;
    getGroupDataAsync(null, getSearchQuery(), previousPageNo);
  }

  function handleSearchTextOnChange(value: string) {
    setFilter(value);
  }

  function getSearchQuery(): string {
    return currentQuery != filter ? currentQuery : filter;
  }

  return (
    <>
      {isLoading && <LoadingIcon />}
      <div className="row mb-3">
        <div className="col-md-4 col-xl-3">
          <div className="card mb-4 rounded-3 shadow-sm">
            <div className="card-header py-3 border-bottom-0">
              <h6 className="my-0 fw-normal">
                Total of groups: {totalGroupRecords}
              </h6>
            </div>
          </div>
        </div>
        <div className="col-md-4 col-xl-3">
          <div className="card mb-4 rounded-3 shadow-sm">
            <div className="card-header py-3 border-bottom-0">
              <h6 className="my-0 fw-normal">
                Total of individual users: {totalUsers}
              </h6>
            </div>
          </div>
        </div>
      </div>
      <DataTableHeader title="View Groups" totalRecords={groupCount} />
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
          <GroupSearch
            getGroupDataAsync={getGroupDataAsync}
            handleSearchTextOnChange={handleSearchTextOnChange}
            data={filter}
          />
        </div>
      </div>
      <GroupDataTable data={groups} search={filter} enableLink={true} />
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
