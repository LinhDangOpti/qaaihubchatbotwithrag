const { useState, useEffect } = window.React;

function MyApp() {
    const [message, setMessage] = useState('');
    const [rows, setRows] = useState([]);
    const [count, setCount] = useState(0);
    const [currentCount, setCurrentCount] = useState(0);
    const [isLoading, setLoading] = useState(false);

    useEffect(() => {
        fetch('/CleanFilesUploadedViaForms/Get', { method: 'GET' })
            .then(handleFetchResponse)
            .then(({ item1, item2, item3 }) => {
                if (item3.isSuccess) {

                    item3.data.forEach(element => {
                        element.isSelected = false;
                    });

                    setRows(item3.data);
                    setMessage(item3.message);
                    setCount(item1);
                    setCurrentCount(item2);
                } else {
                    setMessage('');
                    setCount(0);
                }
            })
            .catch(handleFetchError);
    }, []);

    function handleFetchResponse(response) {
        const contentType = response.headers.get('content-type');
        if (!contentType || !contentType.includes('application/json')) {
            throw new TypeError('Oops, we haven\'t got JSON!');
        }
        return response.json();
    }

    function handleFetchError(error) {
        setMessage(error);
    }

    function onSelectAllClick() {
        const isSelectingAll = !rows.find(x => !x.isSelected);
        setRows(rows.map(row => ({ ...row, isSelected: !isSelectingAll })));
    }

    function onToggleRowSelect(id) {
        setRows(rows.map(row => {

            if (row.id !== id) {
                return row;
            }

            return {
                ...row,
                isSelected: !row.isSelected
            };
        }));
    }

    function onDeleteSelectedFilesClick() {
        if (currentCount > 0) {

            const formData = {
                SelectedIds: rows.filter(x => x.isSelected).map(row => row.id)
            };

            if (confirm(
                'This action is can not be cancelled. Are you sure you want to continue deleting selected files uploaded via forms?')) {
                setLoading(true);
                fetch('/CleanFilesUploadedViaForms/DeleteMedias',
                    {
                        method: 'POST',
                        headers: {
                            'content-type': 'application/json'
                        },
                        body: JSON.stringify(formData)
                    })
                    .then(handleFetchResponse)
                    .then(({ isSuccess, message }) => {
                        if (isSuccess) {
                            setMessage('Our system has received your request for delete files uploaded via forms. This process will take a while. The result will be sent to your email once completed.');
                        } else {
                            setMessage(message);
                        }
                    })
                    .catch(handleFetchError);
            }
        }
    }

    function onDeleteAllFilesClick() {
        if (count > 0) {
            if (confirm(
                'This action is can not be cancelled. Are you sure you want to continue deleting all files uploaded via forms?')) {
                setLoading(true);
                fetch('/CleanFilesUploadedViaForms/DeleteAllMediasUploadedViaForm', { method: 'GET' })
                    .then(handleFetchResponse)
                    .then(({ isSuccess, message }) => {
                        if (isSuccess) {
                            setMessage('Our system has received your request for delete all files uploaded via forms. This process will take a while. The result will be sent to your email once completed.');
                        } else {
                            setMessage(message);
                        }
                    })
                    .catch(handleFetchError);
            }
        }
    }

    function onExportAllFilesClick() {
        if (count > 0) {
            if (confirm(
                'Are you sure you want to continue exporting all files uploaded via forms?')) {
                setLoading(true);
                fetch('/CleanFilesUploadedViaForms/ExportAllMediasUploadedViaForm', { method: 'GET' })
                    .then(handleFetchResponse)
                    .then(({ isSuccess, message }) => {
                        if (isSuccess) {
                            setMessage('Our system has received your request for export all files uploaded via forms. This process will take a while. The result will be sent to your email once completed.');
                        } else {
                            setMessage(message);
                        }
                    })
                    .catch(handleFetchError);
            }
        }
    }

    return (
        <>
            <h3>({currentCount}) files on total of ({count}) files uploaded via forms</h3>
            {message && <pre>{message}</pre>}
            <div class="row">
                <form className="col-auto g-3">
                    <button
                        type="button"
                        className="btn btn-primary mb-3"
                        onClick={onExportAllFilesClick}
                        disabled={!(count > 0) || isLoading}>Export all files uploaded via forms</button>
                </form>
                <form className="col-auto g-3">
                    <button
                        type="button"
                        className="btn btn-primary mb-3 btn-danger"
                        onClick={onDeleteSelectedFilesClick}
                        disabled={!rows.find(x => x.isSelected) || isLoading}>Delete selected files</button>
                </form>
                <form className="col-auto g-3">
                    <button
                        type="button"
                        className="btn btn-primary mb-3 btn-danger"
                        onClick={onDeleteAllFilesClick}
                        disabled={!(count > 0) || isLoading}>Delete all files uploaded via form</button>
                </form>
            </div>
            <DataTable
                rows={rows}
                onSelectAllClick={onSelectAllClick}
                onToggleRowSelect={onToggleRowSelect}
            />
        </>
    );
}

function DataTable({ rows, onSelectAllClick, onToggleRowSelect }) {
    const isSelectAll = !rows.find(x => !x.isSelected);
    return (
        <div>
            <table className="table">
                <thead>
                    <tr>
                        <th scope="col" width="200">
                            <div className="form-check">
                                <label className="form-check-label">
                                    <input className="form-check-input" type="checkbox" checked={isSelectAll} onChange={onSelectAllClick} />
                                    Select/Deselect all files on this page
                                </label>
                            </div>
                        </th>
                        <th scope="col">Id</th>
                        <th scope="col">Name</th>
                        <th scope="col">Type</th>
                        <th scope="col">File Extension</th>
                        <th scope="col">Picked By</th>
                        <th scope="col">Picked Date</th>
                        <th scope="col">Edit Link</th>
                        <th scope="col">Link</th>
                        <th scope="col">Site</th>
                    </tr>
                </thead>
                <tbody>
                    {rows.map(row => (
                        <tr key={row.id}>
                            <th scope="row">
                                <div className="form-check" style={{ textAlign: 'center' }}>
                                    <input className="form-check-input" type="checkbox" checked={row.isSelected} onChange={() => onToggleRowSelect(row.id)} />
                                </div>
                            </th>
                            <td>{row.id}</td>
                            <td>{row.name}</td>
                            <td>{row.type}</td>
                            <td>{row.fileExtension}</td>
                            <td>{row.uploadBy}</td>
                            <td>{row.uploadedDate}</td>
                            <td><a href={row.editLink} target="_blank" rel="noopener noreferrer">Edit Link</a></td>
                            <td><a href={row.link} target="_blank" rel="noopener noreferrer">Link</a></td>
                            <td>{row.site}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
}

const container = document.getElementById('app');
const root = window.ReactDOM.createRoot(container);
root.render(
    <MyApp />
);