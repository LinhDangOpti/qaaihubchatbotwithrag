import { useState, useEffect } from "react";
import { useParams, useNavigate, useLocation } from "react-router-dom";
import { getGroupsOfUserAsync } from "../GroupReportApi";
import LoadingIcon from "../components/Spinner";
import { NextPage } from "../components/NextPage";
import GroupDataTable from "../components/GroupDataTable";
import DataTableHeader from "../components/DataTableHeader";

export default function GroupsOfUser() {
  const params = useParams();
  const navigate = useNavigate();
  const state = useLocation().state;

  const [groups, setGroups] = useState([]);
  const [totalRecords, setTotalRecords] = useState("");
  const [isLoading, setIsLoading] = useState(true);
  const [skipToken, setSkipToken] = useState("");
  const [haveNextPage, setHaveNextPage] = useState(false);
  const [havePreviousPage, setHavePreviousPage] = useState(false);
  const [currentPage, setCurrentPage] = useState(0);

  useEffect(() => {
    getGroupsOfUserDataAsync(state.user.id, null, 0);
  }, []);

  async function getGroupsOfUserDataAsync(
    userId: string,
    skipToken?: string,
    pageNo?: number
  ) {
    try {
      const response = await getGroupsOfUserAsync(userId, skipToken, pageNo);

      if (response && response.groups.length > 0) {
        //populate groups to table
        setGroups(response.groups);

        //set total records
        if (response.totalRecord != null)
          setTotalRecords(response.totalRecord.toLocaleString());

        //store skipToken's value
        if (response.skipToken) {
          setSkipToken(response.skipToken);
          setHaveNextPage(true);
        } else {
          setHaveNextPage(false);
        }

        //set current page
        setCurrentPage(response.currentPage);

        //set visibility to previous page button
        if (response.currentPage > 0) {
          setHavePreviousPage(true);
        } else setHavePreviousPage(false);
      } else {
        setHaveNextPage(false);
      }
    } catch (error) {
      console.log(error);
    } finally {
      setIsLoading(false);
    }
  }

  function handleNextPageClick() {
    getGroupsOfUserDataAsync(params.id, skipToken, currentPage + 1);
  }

  function handlePreviousPageClick() {
    const previousPageNo = currentPage > 1 ? currentPage - 1 : 0;
    getGroupsOfUserDataAsync(params.id, skipToken, previousPageNo);
  }

  function navigateToHome() {
    navigate("/", { state: state });
  }

  function navigateToGroup() {
    navigate(`/groups/${state.group.id}`, {
      state: state,
    });
  }

  return (
    <>
      {isLoading && <LoadingIcon />}
      <DataTableHeader
        title={`View Groups of User "${state.user.displayName}"`}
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
        <div className="col justify-content-end">
          <div className="float-end">
            <button
              type="button"
              className="btn btn-outline-secondary me-3"
              onClick={navigateToHome}
            >
              Back to group list
            </button>
            <button
              type="button"
              className="btn btn-primary"
              onClick={navigateToGroup}
            >
              Back to Group
            </button>
          </div>
        </div>
      </div>
      <GroupDataTable data={groups} search="" enableLink={false} />
      <div className="row">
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
