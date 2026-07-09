import { createRoot } from 'react-dom/client';
import { ToastContainer, toast } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.min.css';
import { DragAndDropBox } from './DragAndDropBox';
import { useCallback, useEffect, useState } from 'react';
import { DndProvider } from 'react-dnd';
import { HTML5Backend } from 'react-dnd-html5-backend';
import './Index.scss';
import Table from './Table';
import { FileResponseModel, PlpResponseModel, getPlpSearchAsync, postFileAsync } from './apis';
const pageSize = 10;

const App = () => {
    const [files, setFiles] = useState<File[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [errors, setErrors] = useState([]);
    const [items, setItems] = useState<PlpResponseModel[]>([]);
    const [activePage, setActivePage] = useState(1);
    const [totalRows, setTotalRows] = useState(0);
    const totalPage = Math.ceil(totalRows / pageSize);
    const [fileSubmittedAt, setFileSubmittedAt] = useState(new Date().toISOString());

    useEffect(() => {
        const loadDataAsync = async (page: number) => {
            setIsLoading(true);
            const { items, totalCount } = await getPlpSearchAsync(page, pageSize);
            setItems(items);
            setTotalRows(totalCount);
            setIsLoading(false);
        };

        loadDataAsync(activePage);
    }, [activePage, fileSubmittedAt]);

    const onFilesChangeHandler = useCallback((files: File[]) => {
        setFiles(files);
    }, []);

    const onPageChange = useCallback((page: number) => {
        setActivePage(page);
    }, []);

    const onFileSubmit = useCallback(() => {
        setErrors([]);
        toast.promise(
            postFileAsync(files[0]),
            {
                pending: 'Uploading file',
            }
        ).then((data: FileResponseModel) => {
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

    return (
        <div className="psp-wrapper container-fluid">
            <h3>Usage guide</h3>
            <ul>
                <li>
                    - Upload a valid <b>Excel Workbook (*.xlsx)</b> file, which only contain one spreadsheet. The spreadsheet should only have one column, where the first row should be the column name and the URLs that should be flagged as PLPs begin at second row.
                </li>
                <li>
                    - Once the excel file is uploaded, the old un-boosted pages will be removed from the table below, all pages that were boosted before will be flagged as "Outdated boosting".
                </li>
                <li>
                    - Old Excel format (*.xls) and Strict Open XML Spreadsheet (*.xlsx) are <b>not</b> supported.
                </li>
                <li>
                    - <a href="/EPiServer/EPiServer.Cms.UI.Admin/default#/ScheduledJobs/detailScheduledJob/c0613bb1-6c51-4c2e-947d-9dcf9f874de7"
                        target='_blank'
                        rel='noopener noreferrer'>Go to scheduled job page</a> to trigger the flagging job.
                </li>
            </ul>
            <DndProvider backend={HTML5Backend}>
                <DragAndDropBox
                    key={fileSubmittedAt}
                    isLoading={isLoading}
                    onFilesChange={onFilesChangeHandler}
                    multiple={false}
                    allowedExtensions={["xlsx"]} />
            </DndProvider>

            <div className='row mt-2'>
                <div className="col-12 text-center">
                    <button
                        className='btn btn-primary'
                        type='button'
                        onClick={onFileSubmit}
                        disabled={!files.length}>Upload</button>
                </div>
            </div>

            {!!files.length && <div className='mt-4'>Selected files:</div>}
            {
                files.map(file =>
                    <div key={file.name}>
                        Name: {file.name}; Length: {file.size} bytes
                    </div>
                )
            }
            {
                errors &&
                <div className="row gy-1 mt-4">
                    {
                        errors.map((error: string, index: number) => {
                            return <div key={index} className="col-12 text-danger">{error}</div>;
                        })
                    }
                </div>
            }

            <div>Total rows: {totalRows}. Total page: {totalPage}</div>

            <Table
                isLoading={isLoading}
                totalPage={totalPage}
                items={items}
                onPageChange={onPageChange}
                activePage={activePage} />
        </div>
    );
};

const root = createRoot(document.getElementById('app'));
root.render(<App />);

const toastRoot = createRoot(document.getElementById('toastRoot'));
toastRoot.render(<ToastContainer pauseOnHover={false} pauseOnFocusLoss={false} className="toast-position" />);