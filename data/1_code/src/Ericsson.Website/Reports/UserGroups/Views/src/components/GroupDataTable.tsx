import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { getUsersInGroupAsync } from "../GroupReportApi";
import { type Group } from "../Types";

export default function GroupDataTable({
  data,
  search,
  enableLink,
}: {
  data: Array<Group>;
  search?: string;
  enableLink?: boolean;
}) {
  return (
    <div className="row">
      <div className="col">
        <table className="table table-bordered">
          <thead>
            <tr>
              <th scope="col">Name</th>
              <th scope="col" className="w-50">
                Description
              </th>
              <th scope="col">Total of users</th>
            </tr>
          </thead>
          <tbody>
            {data.map((group) => (
              <GroupRow
                key={group.id}
                group={group}
                search={search}
                enableLink={enableLink}
              />
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}

function GroupRow({
  group,
  search,
  enableLink,
}: {
  group: Group;
  search: string;
  enableLink: boolean;
}) {
  const [totalUsers, setTotalUsers] = useState(0);

  useEffect(() => {
    getUsersInGroupAsync(group.id, null, 0, null).then((response) => {
      if (response.isSuccess != undefined) {
        console.log(response.message);
      } else {
        if (response.totalRecord != null)
          setTotalUsers(response.totalRecord.toLocaleString());
      }
    });
  }, []);

  return (
    <tr>
      <td>
        {enableLink == true ? (
          <Link
            to={`/groups/${group.id}`}
            state={{ group, searchGroup: search }}
          >
            {group.displayName}
          </Link>
        ) : (
          group.displayName
        )}
      </td>
      <td>{group.description}</td>
      <td>{totalUsers}</td>
    </tr>
  );
}
