import { Link } from "react-router-dom";
import { type Group, type User } from "../Types";

export default function UserDataTable({
  data,
  group,
  searchGroup,
  searchUser,
}: {
  data: Array<User>;
  group: Group;
  searchGroup: string;
  searchUser: string;
}) {
  return (
    <div className="row">
      <div className="col">
        <table className="table table-bordered">
          <thead>
            <tr>
              <th scope="col">Name</th>
              <th scope="col">Email</th>
              <th scope="col">Job Title</th>
            </tr>
          </thead>
          <tbody>
            {data.map((user) => (
              <tr key={user.id}>
                <td>
                  <Link
                    to={`/users/${user.id}`}
                    state={{ group, user, searchGroup, searchUser }}
                  >
                    {user.displayName}
                  </Link>
                </td>
                <td>{user.mail}</td>
                <td>{user.jobTitle}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}
