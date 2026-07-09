import { createRoot } from "react-dom/client";
import { HashRouter, Routes, Route } from "react-router-dom";
import Groups from "./pages/Groups";
import UsersInGroup from "./pages/UsersInGroup";
import GroupsOfUser from "./pages/GroupsOfUser";
import { StrictMode } from "react";

export default function App() {
  return (
    <>
      <Routes>
          <Route path="" element={<Groups/>}/>
          <Route
              path="/groups/:id"
              element={<UsersInGroup/>}
          />
          <Route
              path="/users/:id"
              element={<GroupsOfUser/>}
          />
      </Routes>
    </>
  );
}

const container = document.getElementById("app");
const root = createRoot(container);
root.render(
  <HashRouter>
    <App />
  </HashRouter>
);
