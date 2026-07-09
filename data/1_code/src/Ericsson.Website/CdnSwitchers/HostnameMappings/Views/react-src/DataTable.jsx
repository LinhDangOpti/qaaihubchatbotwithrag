import Row from './Row.js';

function DataTable({ rows, setIsLoading, setMessage, cancelAddingNewRow, onRowDataChanged }) {
    return (
        <div>
            <table className="table table-bordered">
                <thead>
                    <tr>
                        <th scope="col">Id</th>
                        <th scope="col">From Host</th>
                        <th scope="col">To Host</th>
                        <th scope="col">Active</th>
                        <th scope="col">Last Modified At</th>
                        <th scope="col">Last Modified By</th>
                        <th scope="col">Action</th>
                    </tr>
                </thead>
                <tbody>
                    {
                        rows.map((row) =>
                            <Row
                                key={row.id}
                                dataSource={row}
                                setIsLoading={setIsLoading}
                                setMessage={setMessage}
                                cancelAddingNewRow={cancelAddingNewRow}
                                onRowDataChanged={onRowDataChanged}
                            />)
                    }
                </tbody>
            </table>
        </div>
    );
}

export default DataTable;