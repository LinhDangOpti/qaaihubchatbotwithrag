const {useState, useEffect} = window.React;

function MyApp() {
    const [message, setMessage] = useState('Loading...');
    const [rows, setRows] = useState([]);
    const [count, setCount] = useState(0);
    const [isLoading, setLoading] = useState(false);
    // const [availableCount, setAvailableCount] = useState(0);

    useEffect(() => {
        fetch('/CleanupQbankMedia/Get', {method: 'GET'})
            .then(handleFetchResponse)
            .then(({item1, item2}) => {
                if (item1.isSuccess) {
                    item1.data.forEach(element => {
                        element.isSelected = false;
                    });
                    setRows(item1.data);
                    if (item1.data.length === 0) {
                        setMessage("Should import valid excel file from Site setting or have no origin qbanks media in excel were used in CMS system ");
                    } else {
                        let displayMessage = "Loaded data " + item1.message;
                        if (item2.length > 0) {
                            let listIdsNotUse = '';

                            item2.forEach(function (entry) {
                                listIdsNotUse = listIdsNotUse + ", " + entry;
                            });

                            const messageOriginQbankNotUse = "Have (" + item2.length + ") origin qbanks not use: " + listIdsNotUse.replace(/(^,)|(,$)/g, "") + "";
                            displayMessage = displayMessage + ", " + messageOriginQbankNotUse;
                            setMessage(displayMessage);

                        } else {
                            setMessage(displayMessage);
                        }
                    }
                    setCount(item1.data.length);
                    //   setAvailableCount(item1.data.filter(row => !row.disabled).length);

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
        //  const availableRecords = rows.filter(x => !x.disabled);
        const isSelectAll = !rows.find(x => !x.isSelected);

        setRows(rows.map(row => {
            /*          if (row.disabled) {
                          return row;
                      } else {*/
            return ({...row, isSelected: !isSelectAll});
            //   }
        }));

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

    function onDeleteSelectedMediasClick() {
        // const availableRows = rows.filter(x => !x.disabled);
        if (count > 0) {

            const formData = {
                SelectedIds: rows.filter(x => x.isSelected).map(row => row.id)
            };

            if (confirm(
                'This action is can not be cancelled. Are you sure you want to continue deleting selected Qbank media from assets?')) {
                setLoading(true);
                fetch('/CleanupQbankMedia/DeleteQbankMedia',
                    {
                        method: 'POST',
                        headers: {
                            'content-type': 'application/json'
                        },
                        body: JSON.stringify(formData)
                    })
                    .then(handleFetchResponse)
                    .then(({isSuccess, message}) => {
                        if (isSuccess) {
                            setMessage('Our system has received your request for delete Qbank media from assets. This process will take a while. The result will be sent to your email once completed.');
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
            <h3>({count}) Qbank media in assets</h3>
            <pre>{message}</pre>
            <div className="row">
                <form className="col-auto g-3">
                    <button
                        type="button"
                        className="btn btn-primary mb-3 btn-danger"
                        onClick={onDeleteSelectedMediasClick}
                        disabled={!rows.find(x => x.isSelected) || isLoading}>Delete selected Qbank media
                    </button>
                </form>
            </div>
            <DataTable
                rows={rows}
                onSelectAllClick={onSelectAllClick}
                onToggleRowSelect={onToggleRowSelect}
                isLoading={isLoading}
            />
        </>
    );
}

function DataTable({rows, onSelectAllClick, onToggleRowSelect, isLoading}) {
    const isSelectAll = !rows.find(x => !x.isSelected);
    return (
        <div>
            <table className="table">
                <thead>
                <tr>
                    <th scope="col" width="200">
                        <div className="form-check">
                            <label className="form-check-label">
                                <input className="form-check-input" type="checkbox" checked={isSelectAll}
                                       disabled={isLoading} onChange={onSelectAllClick}/>
                                Select/Deselect all Qbank media on this page
                            </label>
                        </div>
                    </th>
                    <th scope="col">CMSMediaId</th>
                    <th scope="col">Name</th>
                    <th scope="col">MediaType</th>
                    <th scope="col">QbankMediaId</th>
                    <th scope="col">QbankObjectId</th>
                    <th scope="col">CMSMediaEditLink</th>
                    <th scope="col">CMSMediaViewLink</th>
                </tr>
                </thead>
                <tbody>
                {rows.map(row => (
                    <>
                        <tr key={row.id}>
                            <th scope="row">
                                <div className="form-check" style={{textAlign: 'center'}}>
                                    <input disabled={row.disabled || isLoading} className="form-check-input"
                                           type="checkbox" checked={row.isSelected}
                                           onChange={() => onToggleRowSelect(row.id)}/>
                                </div>
                            </th>
                            <td>{row.id}</td>
                            <td>{row.name}</td>
                            <td>{row.type}</td>
                            <td>{row.qbankMediaId}</td>
                            <td>{row.qbankObjectId}</td>
                            <td><a href={row.editLink} target="_blank" rel="noopener noreferrer">Edit Link</a></td>
                            <td><a href={row.url} target="_blank" rel="noopener noreferrer">Link</a></td>
                        </tr>
                        {row.listContentRefs.length > 0 &&
                            <>
                                <tr>
                                    <td colSpan="7">
                                        <table className="table">
                                            <thead>
                                            <tr>
                                                <th scope="col">Block/PageId</th>
                                                <th scope="col">Block/PageName</th>
                                                <th scope="col">Block/PageType</th>
                                                <th scope="col">Block/PageEditLink</th>
                                                <th scope="col">PageLink</th>
                                            </tr>
                                            </thead>
                                            <tbody>
                                            {row.listContentRefs.map(row2 => (
                                                <tr key={row2.id}>
                                                    <td>{row2.id}</td>
                                                    <td>{row2.name}</td>
                                                    <td>{row2.type}</td>
                                                    <td><a href={row2.editLink} target="_blank"
                                                           rel="noopener noreferrer">Edit Link</a></td>
                                                    {row2.url !== "" ?
                                                        <>
                                                            <td><a href={row2.url} target="_blank"
                                                                   rel="noopener noreferrer">Link</a></td>
                                                        </>
                                                        : <>
                                                            <td>
                                                                {row2.pagesUrlRefs.length > 1 ?

                                                                    row2.pagesUrlRefs.map((row3, index) => (
                                                                        <a key={index} href={row3} target="_blank"
                                                                           rel="noopener noreferrer">
                                                                            Link,&nbsp;
                                                                        </a>
                                                                    ))
                                                                    :
                                                                    row2.pagesUrlRefs.map((row3, index) => (
                                                                        <a key={index} href={row3} target="_blank"
                                                                           rel="noopener noreferrer">
                                                                            Link
                                                                        </a>
                                                                    ))
                                                                }
                                                            </td>
                                                        </>
                                                    }
                                                </tr>
                                            ))}
                                            </tbody>
                                        </table>

                                    </td>
                                </tr>
                            </>
                        }
                    </>
                ))}
                </tbody>
            </table>
        </div>
    );
}

const container = document.getElementById('app');
const root = window.ReactDOM.createRoot(container);
root.render(
    <MyApp/>
);