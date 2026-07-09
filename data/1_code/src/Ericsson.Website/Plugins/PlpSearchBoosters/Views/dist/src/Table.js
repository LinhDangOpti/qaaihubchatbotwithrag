import { jsx as _jsx, jsxs as _jsxs, Fragment as _Fragment } from "react/jsx-runtime";
import Pagination from "./Pagination";
import Spinner from "./Spinner";
const Table = ({ isLoading, items, activePage, totalPage, onPageChange }) => {
    return (_jsx("div", { className: "psp-tablet", children: isLoading ?
            _jsx(Spinner, {})
            :
                _jsxs(_Fragment, { children: [items && (_jsxs("table", { className: "table", children: [_jsx("thead", { children: _jsxs("tr", { children: [_jsx("th", { scope: "col", children: "Content Id" }), _jsx("th", { scope: "col", children: "Content language" }), _jsx("th", { scope: "col", children: "Content name" }), _jsx("th", { scope: "col", children: "Boosting" }), _jsx("th", { scope: "col", children: "Outdated boosting" }), _jsx("th", { scope: "col", children: "Edit url" }), _jsx("th", { scope: "col", children: "Read url" })] }) }), _jsx("tbody", { children: items.map((item, key) => {
                                        return (_jsxs("tr", { children: [_jsx("td", { scope: "row", children: item.contentId }), _jsx("td", { children: item.contentLanguage }), _jsx("td", { children: item.contentName }), _jsx("td", { children: item.isBoosted ? "Yes" : "No" }), _jsx("td", { children: item.isOutdated ? "Yes" : "No" }), _jsx("td", { children: _jsx("a", { href: item.editUrl, target: "_blank", rel: "noopener noreferrer", children: "Edit" }) }), _jsx("td", { children: _jsx("a", { href: item.publicUrl, target: "_blank", rel: "noopener noreferrer", children: "View" }) })] }, key));
                                    }) })] })), !items.length && _jsx("p", { children: "No Data" }), !!items.length && _jsx(Pagination, { currentPage: activePage, totalPage: totalPage, onPageChange: onPageChange })] }) }));
};
export default Table;
