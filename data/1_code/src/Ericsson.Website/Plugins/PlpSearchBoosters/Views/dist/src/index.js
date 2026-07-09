var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
import { jsx as _jsx, jsxs as _jsxs } from "react/jsx-runtime";
import { createRoot } from 'react-dom/client';
import { ToastContainer, toast } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.min.css';
import { DragAndDropBox } from './DragAndDropBox';
import { useCallback, useEffect, useState } from 'react';
import { DndProvider } from 'react-dnd';
import { HTML5Backend } from 'react-dnd-html5-backend';
import './Index.scss';
import Table from './Table';
import { getPlpSearchAsync, postFileAsync } from './apis';
const pageSize = 10;
const App = () => {
    const [files, setFiles] = useState([]);
    const [isLoading, setIsLoading] = useState(true);
    const [errors, setErrors] = useState([]);
    const [items, setItems] = useState([]);
    const [activePage, setActivePage] = useState(1);
    const [totalRows, setTotalRows] = useState(0);
    const totalPage = Math.ceil(totalRows / pageSize);
    const [fileSubmittedAt, setFileSubmittedAt] = useState(new Date().toISOString());
    useEffect(() => {
        const loadDataAsync = (page) => __awaiter(void 0, void 0, void 0, function* () {
            setIsLoading(true);
            const { items, totalCount } = yield getPlpSearchAsync(page, pageSize);
            setItems(items);
            setTotalRows(totalCount);
            setIsLoading(false);
        });
        loadDataAsync(activePage);
    }, [activePage, fileSubmittedAt]);
    const onFilesChangeHandler = useCallback((files) => {
        setFiles(files);
    }, []);
    const onPageChange = useCallback((page) => {
        setActivePage(page);
    }, []);
    const onFileSubmit = useCallback(() => {
        setErrors([]);
        toast.promise(postFileAsync(files[0]), {
            pending: 'Uploading file',
        }).then((data) => {
            const { messages, isSuccess } = data || {};
            if (isSuccess) {
                setActivePage(1);
                setFiles([]);
                setIsLoading(false);
                setFileSubmittedAt(new Date().toISOString());
                toast.success('Upload successful');
                return;
            }
            if (messages && messages.length) {
                toast.error('Upload failed');
                setErrors(messages);
            }
        });
    }, [files]);
    return (_jsxs("div", { className: "psp-wrapper container-fluid", children: [_jsx("h3", { children: "Usage guide" }), _jsxs("ul", { children: [_jsxs("li", { children: ["- Upload a valid ", _jsx("b", { children: "Excel Workbook (*.xlsx)" }), " file, which only contain one spreadsheet. The spreadsheet should only have one column, where the first row should be the column name and the URLs that should be flagged as PLPs begin at second row."] }), _jsx("li", { children: "- Once the excel file is uploaded, the old un-boosted pages will be removed from the table below, all pages that were boosted before will be flagged as \"Outdated boosting\"." }), _jsxs("li", { children: ["- Old Excel format (*.xls) and Strict Open XML Spreadsheet (*.xlsx) are ", _jsx("b", { children: "not" }), " supported."] }), _jsxs("li", { children: ["- ", _jsx("a", { href: "/EPiServer/EPiServer.Cms.UI.Admin/default#/ScheduledJobs/detailScheduledJob/c0613bb1-6c51-4c2e-947d-9dcf9f874de7", target: '_blank', rel: 'noopener noreferrer', children: "Go to scheduled job page" }), " to trigger the flagging job."] })] }), _jsx(DndProvider, { backend: HTML5Backend, children: _jsx(DragAndDropBox, { isLoading: isLoading, onFilesChange: onFilesChangeHandler, multiple: false, allowedExtensions: ["xlsx"] }, fileSubmittedAt) }), _jsx("div", { className: 'row mt-2', children: _jsx("div", { className: "col-12 text-center", children: _jsx("button", { className: 'btn btn-primary', type: 'button', onClick: onFileSubmit, disabled: !files.length, children: "Upload" }) }) }), !!files.length && _jsx("div", { className: 'mt-4', children: "Selected files:" }), files.map(file => _jsxs("div", { children: ["Name: ", file.name, "; Length: ", file.size, " bytes"] }, file.name)), errors &&
                _jsx("div", { className: "row gy-1 mt-4", children: errors.map((error, index) => {
                        return _jsx("div", { className: "col-12 text-danger", children: error }, index);
                    }) }), _jsxs("div", { children: ["Total rows: ", totalRows, ". Total page: ", totalPage] }), _jsx(Table, { isLoading: isLoading, totalPage: totalPage, items: items, onPageChange: onPageChange, activePage: activePage })] }));
};
const root = createRoot(document.getElementById('app'));
root.render(_jsx(App, {}));
const toastRoot = createRoot(document.getElementById('toastRoot'));
toastRoot.render(_jsx(ToastContainer, { pauseOnHover: false, pauseOnFocusLoss: false, className: "toast-position" }));
