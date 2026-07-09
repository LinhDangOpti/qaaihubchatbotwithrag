import { addAsync, deleteAsync, updateAsync } from './api.js';

const { useState } = window.React;

export default function Row({ dataSource, setIsLoading, setMessage, cancelAddingNewRow, onRowDataChanged }) {
    const [isEditing, setIsEditing] = useState(dataSource.id === -1);
    const [fromHost, setFromHost] = useState('');
    const [toHost, setToHost] = useState('');
    const [isActive, setIsActive] = useState(false);

    const handleSave = async () => {
        const submitData = {
            id: dataSource.id,
            fromHost,
            toHost,
            isActive,
        };

        setIsLoading(true);
        if (dataSource.id === - 1) {
            // handle add new
            const { isSuccess, message } = await addAsync(submitData);
            setMessage(message);
            if (isSuccess) {
                onRowDataChanged();
            } else {
                setIsLoading(false);
            }

        } else { // handle update
            const { isSuccess, message } = await updateAsync(submitData);
            setMessage(message);
            if (isSuccess) {
                onRowDataChanged();
                setIsEditing(false);
            } else {
                setIsLoading(false);
            }
        }
    };

    const handleRemove = async () => {
        console.log('rowId ======= ', dataSource.id);
        if (confirm(`You're about to remove this mapping: ${JSON.stringify(dataSource)}. Are you sure that you want to continue?`)) {
            const { isSuccess, message } = await deleteAsync(dataSource.id);
            setMessage(message);
            if (isSuccess) {
                onRowDataChanged();
            } else {
                setIsLoading(false);
            }
        }
    };

    const handleCancelClick = () => {
        if (dataSource.id < 0) {
            // cancel adding new row
            cancelAddingNewRow();
        } else {
            // cancel updating existing row
            setIsEditing(false);
        }
    };

    const shouldDisableSaveButton = () => !fromHost || !fromHost.trim() || !toHost || !toHost.trim();

    const handleFromHostChange = (e) => {
        setFromHost(e.target.value);
    };

    const handleToHostChange = (e) => {
        setToHost(e.target.value);
    };

    const handleEditClick = () => {
        setFromHost(dataSource.fromHost);
        setToHost(dataSource.toHost);
        setIsActive(dataSource.isActive);
        setIsEditing(true);
    };

    return (
        <tr>
            <td>{dataSource.id}</td>
            <td>
                {
                    isEditing ?
                        <input className='form-control' value={fromHost} onChange={handleFromHostChange} maxLength={255} />
                        :
                        dataSource.fromHost
                }
            </td>
            <td>
                {
                    isEditing ?
                        <input className='form-control' value={toHost} onChange={handleToHostChange} maxLength={255} />
                        :
                        dataSource.toHost
                }
            </td>
            <td>
                <div className="form-check" style={{ textAlign: 'center' }}>
                    <input
                        className="form-check-input"
                        maxLength={255}
                        type="checkbox"
                        checked={isEditing ? isActive : dataSource.isActive}
                        disabled={!isEditing}
                        onChange={() => setIsActive(!isActive)}
                    />
                </div>
            </td>
            <td>
                {dataSource.lastModifiedAtUtc}
            </td>
            <td>
                {dataSource.lastModifiedBy}
            </td>
            <td>
                {isEditing ?
                    <div>
                        <button className="btn btn-primary" style={{ marginRight: '1rem' }} onClick={handleSave} disabled={shouldDisableSaveButton()}>Save</button>
                        <button className="btn btn-warning" style={{ marginRight: '1rem' }} onClick={handleCancelClick}>Cancel</button>
                    </div>
                    :
                    <div>
                        <button className="btn btn-primary" style={{ marginRight: '1rem' }} onClick={handleEditClick}>Edit</button>
                        <button className="btn btn-danger" style={{ marginRight: '1rem' }} onClick={handleRemove}>Remove</button>
                    </div>
                }
            </td>
        </tr>

    );
}