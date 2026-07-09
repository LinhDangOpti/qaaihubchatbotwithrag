async function handleFetchResponse(response: Response) {
  if (!response.ok) {
    const bodyText = await response.text();
    return {
      isSuccess: false,
      message: bodyText,
    };
  }

  const contentType = response.headers.get("content-type");
  if (!contentType || !contentType.includes("application/json")) {
    throw new TypeError("Oops, we haven't got JSON!");
  }

  return response.json();
}

export function getGroupsAsync(
  skipToken: string,
  query: string,
  pageNo: number
) {
  const baseUrl = "/UserGroupsReport/GetGroups";

  if (skipToken === undefined || skipToken == null) skipToken = "";

  if (query === undefined || query == null) query = "";

  const requestUrl = `${baseUrl}?skipToken=${skipToken}&query=${query}&pageNo=${pageNo}`;

  return fetch(requestUrl, { method: "GET" }).then(handleFetchResponse);
}

export function getUsersInGroupAsync(
  groupId: string,
  skipToken: string,
  pageNo: number,
  searchQuery: string
) {
  const baseUrl = `/UserGroupsReport/GetUsersInGroup?groupId=${groupId}&pageNo=${pageNo}`;

  if (!skipToken) skipToken = "";

  if (!searchQuery) searchQuery = "";

  const requestUrl = `${baseUrl}&skipToken=${skipToken}&searchQuery=${searchQuery}`;

  return fetch(requestUrl, { method: "GET" }).then(handleFetchResponse);
}

export function getGroupsOfUserAsync(
  userId: string,
  skipToken: string,
  pageNo: number
) {
  let baseUrl = `/UserGroupsReport/GetGroupsOfUser?userId=${userId}&pageNo=${pageNo}`;
  if (skipToken) {
    baseUrl += `&skipToken=${skipToken}`;
  }
  return fetch(baseUrl, { method: "GET" }).then(handleFetchResponse);
}

export function getTotalUsersAsync() {
  return fetch("/UserGroupsReport/GetTotalUsers", { method: "GET" }).then(
    handleFetchResponse
  );
}

export function getTotalGroupsAsync() {
  return fetch("/UserGroupsReport/GetTotalGroups", { method: "GET" }).then(
    handleFetchResponse
  );
}
