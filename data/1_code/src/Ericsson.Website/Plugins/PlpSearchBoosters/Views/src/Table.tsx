import { PlpResponseModel } from "./apis";
import Pagination from "./Pagination";
import Spinner from "./Spinner";

export interface TableModel {
    isLoading: boolean,
    items: PlpResponseModel[],
    totalPage: number,
    activePage: number,
    onPageChange: (page: number) => void,
}

const Table = ({ isLoading, items, activePage, totalPage, onPageChange }: TableModel) => {
    return (
        <div className="psp-tablet">
            {
                isLoading ?
                    <Spinner />
                    :
                    <>
                        {items && (
                            <table className="table">
                                <thead>
                                    <tr>
                                        <th scope="col">Content Id</th>
                                        <th scope="col">Content language</th>
                                        <th scope="col">Content name</th>
                                        <th scope="col">Boosting</th>
                                        <th scope="col">Outdated boosting</th>
                                        <th scope="col">Edit url</th>
                                        <th scope="col">Read url</th>
                                    </tr>
                                </thead>

                                <tbody>
                                    {items.map((item: PlpResponseModel, key: number) => {
                                        return (
                                            <tr key={key}>
                                                <td scope="row">{item.contentId}</td>
                                                <td>{item.contentLanguage}</td>
                                                <td>{item.contentName}</td>
                                                <td>{item.isBoosted ? "Yes" : "No"}</td>
                                                <td>{item.isOutdated ? "Yes" : "No"}</td>
                                                <td><a href={item.editUrl} target="_blank" rel="noopener noreferrer">Edit</a></td>
                                                <td><a href={item.publicUrl} target="_blank" rel="noopener noreferrer">View</a></td>
                                            </tr>
                                        );
                                    })}
                                </tbody>
                            </table>
                        )}

                        {!items.length && <p>No Data</p>}
                        {!!items.length && <Pagination
                            currentPage={activePage}
                            totalPage={totalPage}
                            onPageChange={onPageChange} />}
                    </>
            }
        </div>
    );
};

export default Table;