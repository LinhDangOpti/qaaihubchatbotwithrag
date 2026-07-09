import { jsx as _jsx, jsxs as _jsxs, Fragment as _Fragment } from "react/jsx-runtime";
import * as classNames from "classnames";
import * as React from "react";
const Pagination = (props) => {
    const { onPageChange, totalPage, currentPage } = props;
    const start = currentPage > 1 ? currentPage - 1 : currentPage;
    const end = start + 2 > totalPage ? totalPage : start + 2;
    const handlePagerClick = (event) => {
        var _a;
        const elem = event.target;
        const page = ((_a = elem === null || elem === void 0 ? void 0 : elem.dataset) === null || _a === void 0 ? void 0 : _a.page) || '0';
        onPageChange(parseInt(page));
    };
    return (_jsx(_Fragment, { children: _jsxs("ul", { className: "psp-pagination", children: [_jsx("li", { onClick: handlePagerClick, className: classNames('previous', {
                        'disabled': currentPage <= 1,
                    }), "data-page": currentPage - 1, children: "Previous" }), Array.from({ length: end - start + 1 }, (_, i) => i + start).map((value, key) => {
                    return _jsx("li", { onClick: handlePagerClick, "data-page": value, className: `number ${value === currentPage ? 'current' : ''}`, children: value }, key);
                }), _jsx("li", { onClick: handlePagerClick, className: classNames('next', {
                        'disabled': currentPage >= totalPage,
                    }), "data-page": currentPage + 1, children: "Next" })] }) }));
};
export default Pagination;
