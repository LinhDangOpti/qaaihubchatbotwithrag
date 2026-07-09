"use strict";
(self["webpackChunkviews"] = self["webpackChunkviews"] || []).push([["groups"],{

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

/***/ "./src/components/GroupDataTable.tsx":
/*!*******************************************!*\
  !*** ./src/components/GroupDataTable.tsx ***!
  \*******************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   "default": () => (/* binding */ GroupDataTable)
/* harmony export */ });
/* harmony import */ var react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! react/jsx-runtime */ "./node_modules/react/jsx-runtime.js");

function GroupDataTable({ data }) {
    return ((0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("div", Object.assign({ className: "row" }, { children: (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("div", Object.assign({ className: "col" }, { children: (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsxs)("table", Object.assign({ className: "table table-bordered" }, { children: [(0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("thead", { children: (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsxs)("tr", { children: [(0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("th", Object.assign({ scope: "col" }, { children: "Name" })), (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("th", Object.assign({ scope: "col" }, { children: "Description" }))] }) }), (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("tbody", { children: data.map((group) => ((0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsxs)("tr", { children: [(0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("td", { children: (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("a", Object.assign({ href: "/usergroupsreport/UsersInGroup?groupId=" + group.id }, { children: group.displayName })) }), (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("td", { children: group.description })] }, group.id))) })] })) })) })));
}


/***/ }),

/***/ "./src/components/GroupSearch.tsx":
/*!****************************************!*\
  !*** ./src/components/GroupSearch.tsx ***!
  \****************************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony export */ __webpack_require__.d(__webpack_exports__, {
/* harmony export */   "default": () => (/* binding */ GroupSearch)
/* harmony export */ });
/* harmony import */ var react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! react/jsx-runtime */ "./node_modules/react/jsx-runtime.js");
/* harmony import */ var react__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! react */ "./node_modules/react/index.js");
/* harmony import */ var react__WEBPACK_IMPORTED_MODULE_1___default = /*#__PURE__*/__webpack_require__.n(react__WEBPACK_IMPORTED_MODULE_1__);


function GroupSearch({ getGroupDataAsync, handleFilterValue, }) {
    const [searchText, setSearchText] = (0,react__WEBPACK_IMPORTED_MODULE_1__.useState)("");
    function handleSearch() {
        handleFilterValue(searchText);
        getGroupDataAsync(null, searchText);
    }
    function handleSearchTextChange(event) {
        setSearchText(event.target.value);
    }
    return ((0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsxs)("div", Object.assign({ className: "row g-3" }, { children: [(0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("div", Object.assign({ className: "col-10" }, { children: (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("input", { type: "text", className: "form-control", placeholder: "Find groups which starts with name", onChange: handleSearchTextChange }) })), (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("div", Object.assign({ className: "col-2 d-grid" }, { children: (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("button", Object.assign({ type: "button", className: "btn btn-primary mb-3", onClick: handleSearch }, { children: "Search" })) }))] })));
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

/***/ "./src/pages/groups.tsx":
/*!******************************!*\
  !*** ./src/pages/groups.tsx ***!
  \******************************/
/***/ ((__unused_webpack_module, __webpack_exports__, __webpack_require__) => {

__webpack_require__.r(__webpack_exports__);
/* harmony import */ var react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__ = __webpack_require__(/*! react/jsx-runtime */ "./node_modules/react/jsx-runtime.js");
/* harmony import */ var react_dom_client__WEBPACK_IMPORTED_MODULE_1__ = __webpack_require__(/*! react-dom/client */ "./node_modules/react-dom/client.js");
/* harmony import */ var _components_GroupDataTable__WEBPACK_IMPORTED_MODULE_2__ = __webpack_require__(/*! ../components/GroupDataTable */ "./src/components/GroupDataTable.tsx");
/* harmony import */ var _GroupReportApi__WEBPACK_IMPORTED_MODULE_3__ = __webpack_require__(/*! ../GroupReportApi */ "./src/GroupReportApi.ts");
/* harmony import */ var _components_Spinner__WEBPACK_IMPORTED_MODULE_4__ = __webpack_require__(/*! ../components/Spinner */ "./src/components/Spinner.tsx");
/* harmony import */ var _components_NextPage__WEBPACK_IMPORTED_MODULE_5__ = __webpack_require__(/*! ../components/NextPage */ "./src/components/NextPage.tsx");
/* harmony import */ var _components_GroupSearch__WEBPACK_IMPORTED_MODULE_6__ = __webpack_require__(/*! ../components/GroupSearch */ "./src/components/GroupSearch.tsx");
/* harmony import */ var react__WEBPACK_IMPORTED_MODULE_7__ = __webpack_require__(/*! react */ "./node_modules/react/index.js");
/* harmony import */ var react__WEBPACK_IMPORTED_MODULE_7___default = /*#__PURE__*/__webpack_require__.n(react__WEBPACK_IMPORTED_MODULE_7__);
var __awaiter = (undefined && undefined.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};








function Groups() {
    const [groups, setGroups] = (0,react__WEBPACK_IMPORTED_MODULE_7__.useState)([]);
    const [isLoading, setIsLoading] = (0,react__WEBPACK_IMPORTED_MODULE_7__.useState)(true);
    const [skipToken, setSkipToken] = (0,react__WEBPACK_IMPORTED_MODULE_7__.useState)("");
    const [haveNextPage, setHaveNextPage] = (0,react__WEBPACK_IMPORTED_MODULE_7__.useState)(false);
    const [filter, setFilter] = (0,react__WEBPACK_IMPORTED_MODULE_7__.useState)("");
    (0,react__WEBPACK_IMPORTED_MODULE_7__.useEffect)(() => {
        getGroupDataAsync();
    }, []);
    function getGroupDataAsync(skipToken, query) {
        return __awaiter(this, void 0, void 0, function* () {
            setIsLoading(true);
            return (0,_GroupReportApi__WEBPACK_IMPORTED_MODULE_3__.getGroupsAsync)(skipToken, query)
                .then((response) => {
                console.log(response);
                if (response && response.groups.length > 0) {
                    //populate groups to table
                    setGroups(response.groups);
                    //store filter's value
                    if (response.filter) {
                        setFilter(response.filter);
                    }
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
            })
                .finally(() => setIsLoading(false));
        });
    }
    function handleNextPageClick() {
        console.log(`Handle next page: ${skipToken} && ${filter}`);
        getGroupDataAsync(skipToken, filter);
    }
    function handleFilterValue(value) {
        setFilter(value);
    }
    return ((0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsxs)(react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.Fragment, { children: [isLoading && (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)(_components_Spinner__WEBPACK_IMPORTED_MODULE_4__["default"], {}), (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsxs)("div", Object.assign({ className: "row" }, { children: [(0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("div", Object.assign({ className: "col" }, { children: haveNextPage && ((0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)(_components_NextPage__WEBPACK_IMPORTED_MODULE_5__.NextPage, { handleNextPageClick: handleNextPageClick })) })), (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)("div", Object.assign({ className: "col" }, { children: (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)(_components_GroupSearch__WEBPACK_IMPORTED_MODULE_6__["default"], { getGroupDataAsync: getGroupDataAsync, handleFilterValue: handleFilterValue }) }))] })), (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)(_components_GroupDataTable__WEBPACK_IMPORTED_MODULE_2__["default"], { data: groups }), haveNextPage && (0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)(_components_NextPage__WEBPACK_IMPORTED_MODULE_5__.NextPage, { handleNextPageClick: handleNextPageClick })] }));
}
const container = document.getElementById("app");
const root = (0,react_dom_client__WEBPACK_IMPORTED_MODULE_1__.createRoot)(container);
root.render((0,react_jsx_runtime__WEBPACK_IMPORTED_MODULE_0__.jsx)(Groups, {}));


/***/ })

},
/******/ __webpack_require__ => { // webpackRuntimeModules
/******/ var __webpack_exec__ = (moduleId) => (__webpack_require__(__webpack_require__.s = moduleId))
/******/ __webpack_require__.O(0, ["vendors"], () => (__webpack_exec__("./src/pages/groups.tsx")));
/******/ var __webpack_exports__ = __webpack_require__.O();
/******/ }
]);
//# sourceMappingURL=groups.js.map