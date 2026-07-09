const { useState, useEffect } = window.React;

function MyApp() {
    const [message, setMessage] = useState('');
    const [rows, setRows] = useState([]);
    const [count, setCount] = useState(0);

    useEffect(() => {
        fetch('/CleanUpNonCompliantMedia/Get', { method: 'GET' })
            .then(handleFetchResponse)
            .then(({ data, isSuccess, message }) => {
                if (isSuccess) {

                    data.forEach(element => {
                        element.isSelected = false;
                    });

                    setRows(data);
                    setMessage('');
                    setCount(data.length);
                } else {
                    setMessage(message);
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

    function onSubmitClick() {
        if (count > 0) {

            const formData = {
                SelectedIds: rows.filter(x => x.isSelected).map(row => row.id)
            };

            if (confirm(
                'This action is can not be cancelled. Are you sure you want to continue deleting all videos without references?')) {
                fetch('/CleanUpNonCompliantMedia/DeleteVideos',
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
                            setMessage('Our system has received your request for delete all videos without references. This process will take a while. The result will be sent to your email once completed.');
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
            <h3>All Videos In Assets Without References ({count})</h3>
            {message && <pre>{message}</pre>}
            <form className="row g-3">
                <div className="col-auto">
                    <button
                        type="button"
                        className="btn btn-primary mb-3 btn-danger"
                        onClick={onSubmitClick}
                        disabled={!rows.find(x => x.isSelected)}>Delete videos</button>
                </div>
            </form>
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
                                    Select/Deselect all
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
                            <td><a href={row.url} target="_blank" rel="noopener noreferrer">Link</a></td>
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