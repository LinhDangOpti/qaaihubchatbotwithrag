"use strict";
(self["webpackChunkviews"] = self["webpackChunkviews"] || []).push([["usersInGroup"],{

/***/ "./src/GroupReportApi.ts":
/*!*******************************!*\
  !*** ./src/GroupReportApi.ts ***!
  \*******************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   "getGroupsAsync": () => (/* binding */ getGroupsAsync),
/* harmony export */   "getUsersInGroupAsync": () => (/* binding */ getUsersInGroupAsync)
/* harmony export */ });
var __awaiter = (undefined && undefined.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
function handleFetchResponse(response) {
    return __awaiter(this, void 0, void 0, function* () {
        if (!response.ok) {
            const bodyText = yield response.text();
            return {
                isSuccess: false,
                message: bodyText,
            };
        }
        const contentType = response.headers.get("content-type");
        if (!contentType || !contentType.includes("application/json")) {
            throw new TypeError("Oops, we haven't got JSON!");
        }
        const object = yield response.json();
        return object;
    });
}
function getGroupsAsync(skipToken, query) {
    let baseUrl = "/UserGroupsReport/GetGroups";
    if (skipToken || query) {
        baseUrl += "?";
        if (skipToken) {
            baseUrl += `skipToken=${skipToken}`;
        }
        if (skipToken && query) {
            baseUrl += "&";
        }
        if (query) {
            baseUrl += `query=${query}`;
        }
    }
    return fetch(baseUrl, { method: "GET" }).then(handleFetchResponse);
}
function getUsersInGroupAsync(groupId, skipToken) {
    let baseUrl = `/UserGroupsReport/GetUsersInGroup?groupId=${groupId}`;
    if (skipToken) {
        baseUrl += `&skipToken=${skipToken}`;
    }
    return fetch(baseUrl, { method: "GET" }).then(handleFetchResponse);
}


/***/ }),

/***/ "./src/components/NextPage.tsx":
/*!*************************************!*\
  !*** ./src/components/NextPage.tsx ***!
  \*************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   "NextPage": () => (/* binding */ NextPage)
/* harmony export */ });
/* harmony import */ var react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! react/jsx-runtime */ "./node_modules/react/jsx-runtime.js");

function NextPage({ handleNextPageClick, }) {
    return ((0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("div", Object.assign({ className: "row mb-3" }, { children: (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("div", Object.assign({ className: "col" }, { children: (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("button", Object.assign({ type: "button", className: "btn btn-primary", onClick: handleNextPageClick }, { children: "Next page" })) })) })));
}


/***/ }),

/***/ "./src/components/Spinner.tsx":
/*!************************************!*\
  !*** ./src/components/Spinner.tsx ***!
  \************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   "default": () => (/* binding */ LoadingIcon)
/* harmony export */ });
/* harmony import */ var react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! react/jsx-runtime */ "./node_modules/react/jsx-runtime.js");

function LoadingIcon() {
    return ((0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("div", Object.assign({ className: "loading-background", style: {
            position: "absolute",
            background: "rgba(255,255,255,0.8)",
            top: "0",
            left: "0",
            bottom: 0,
            right: 0,
            zIndex: "9",
            display: "flex",
            justifyContent: "center",
            alignItems: "center",
        } }, { children: (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("div", Object.assign({ className: "spinner-border mb-2", role: "status" }, { children: (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("span", Object.assign({ className: "visually-hidden" }, { children: "Loading..." })) })) })));
}


/***/ }),

/***/ "./src/components/UserDataTable.tsx":
/*!******************************************!*\
  !*** ./src/components/UserDataTable.tsx ***!
  \******************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   "default": () => (/* binding */ UserDataTable)
/* harmony export */ });
/* harmony import */ var react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! react/jsx-runtime */ "./node_modules/react/jsx-runtime.js");

function UserDataTable({ data }) {
    return ((0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("div", Object.assign({ className: "row" }, { children: (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("div", Object.assign({ className: "col" }, { children: (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsxs)("table", Object.assign({ className: "table table-bordered" }, { children: [(0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("thead", { children: (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsxs)("tr", { children: [(0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("th", Object.assign({ scope: "col" }, { children: "Name" })), (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("th", Object.assign({ scope: "col" }, { children: "Email" })), (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("th", Object.assign({ scope: "col" }, { children: "Job Title" }))] }) }), (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("tbody", { children: data.map((user) => ((0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsxs)("tr", { children: [(0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("td", { children: (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("a", Object.assign({ href: "/usergroupsreport/GroupsOfUser?userId=" + user.id }, { children: user.displayName })) }), (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("td", { children: user.mail }), (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("td", { children: user.jobTitle })] }, user.id))) })] })) })) })));
}


/***/ }),

/***/ "./src/pages/usersInGroup.tsx":
/*!************************************!*\
  !*** ./src/pages/usersInGroup.tsx ***!
  \************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony import */ var react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! react/jsx-runtime */ "./node_modules/react/jsx-runtime.js");
/* harmony import */ var react_dom_client__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! react-dom/client */ "./node_modules/react-dom/client.js");
/* harmony import */ var _components_UserDataTable__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ../components/UserDataTable */ "./src/components/UserDataTable.tsx");
/* harmony import */ var _GroupReportApi__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! ../GroupReportApi */ "./src/GroupReportApi.ts");
/* harmony import */ var _components_Spinner__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! ../components/Spinner */ "./src/components/Spinner.tsx");
/* harmony import */ var _components_NextPage__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! ../components/NextPage */ "./src/components/NextPage.tsx");
var __awaiter = (undefined && undefined.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};






const { useState, useEffect } = window.React;
function UsersInGroup() {
    const groupId = new URLSearchParams(document.location.search).get("groupId");
    const [users, setUsers] = useState([]);
    const [isLoading, setIsLoading] = useState(true);
    const [skipToken, setSkipToken] = useState("");
    const [haveNextPage, setHaveNextPage] = useState(false);
    useEffect(() => {
        getUsersInGroupDataAsync();
    }, []);
    function getUsersInGroupDataAsync(skipToken) {
        return __awaiter(this, void 0, void 0, function* () {
            setIsLoading(true);
            return (0,_GroupReportApi__WEBPACK_IMPORTED_MODULE_3__.getUsersInGroupAsync)(groupId, skipToken)
                .then((response) => {
                console.log(response);
                if (response.isSuccess != undefined) {
                    console.log(response.message);
                }
                else {
                    if (response && response.users.length > 0) {
                        //populate groups to table
                        setUsers(response.users);
                        //store skipToken's value
                        if (response.skipToken) {
                            setSkipToken(response.skipToken);
                            setHaveNextPage(true);
                        }
                        else {
                            setHaveNextPage(false);
                        }
                    }
                    else {
                        setHaveNextPage(false);
                    }
                }
            })
                .finally(() => setIsLoading(false));
        });
    }
    function handleNextPageClick() {
        (0,_GroupReportApi__WEBPACK_IMPORTED_MODULE_3__.getUsersInGroupAsync)(groupId, skipToken);
    }
    function handleBackToGroupListClick() {
        window.location.href = "/usergroupsreport/index";
    }
    return ((0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsxs)(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.Fragment, { children: [isLoading && (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)(_components_Spinner__WEBPACK_IMPORTED_MODULE_4__["default"], {}), (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("div", Object.assign({ className: "row" }, { children: (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsxs)("div", Object.assign({ className: "col" }, { children: [(0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("button", Object.assign({ type: "button", className: "btn btn-primary", onClick: handleBackToGroupListClick }, { children: "Back to group list" })), haveNextPage && ((0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)(_components_NextPage__WEBPACK_IMPORTED_MODULE_5__.NextPage, { handleNextPageClick: handleNextPageClick }))] })) })), (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)(_components_UserDataTable__WEBPACK_IMPORTED_MODULE_2__["default"], { data: users }), haveNextPage && (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)(_components_NextPage__WEBPACK_IMPORTED_MODULE_5__.NextPage, { handleNextPageClick: handleNextPageClick })] }));
}
const container = document.getElementById("app");
const root = (0,react_dom_client__WEBPACK_IMPORTED_MODULE_1__.createRoot)(container);
root.render((0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)(UsersInGroup, {}));


/***/ })

},
/******/ __webpack_require__ => { // webpackRuntimeModules
/******/ var __webpack_exec__ = (moduleId) => (__webpack_require__(__webpack_require__.s = moduleId))
/******/ __webpack_require__.O(0, ["vendors"], () => (__webpack_exec__("./src/pages/usersInGroup.tsx")));
/******/ var __webpack_exports__ = __webpack_require__.O();
/******/ }
]);
//# sourceMappingURL=usersInGroup.js.map