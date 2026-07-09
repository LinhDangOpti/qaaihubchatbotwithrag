/* eslint-disable @typescript-eslint/no-empty-function */
import {
    UpdateReferencesResults,
    UpdateStatus,
} from '../models/common';

export type UpdateResultComponentProps = {
    updateData: UpdateReferencesResults;
}
export const UpdateResultComponent = (props: UpdateResultComponentProps) => {
    const {
        updateData,
    } = props;
    return updateData?.updateInfos?.length > 0 && <>
        <li>
            <span><b>Last update information:</b></span>

            <ul style={{ fontSize: '14px' }}>
                {updateData.message && <li>
                    <li>
                        <span>Summary message: <span className={updateData.isSuccess ? 'info' : 'error'}>{updateData.message}</span></span>
                    </li>
                </li>}
                <li>
                    <span>Total request contents: <strong>{updateData.updateInfos.length}</strong></span>
                </li>
                {updateData.runInScheduleJob && (
                    <>
                        <li>
                            The task is scheduled to run at: <strong>{new Date(updateData.nextScheduleJobRun).toLocaleString()} local time</strong>
                        </li>
                        <li>
                            You will receive an email notification once it is completed.
                        </li>
                    </>
                )}
                {!updateData.runInScheduleJob && <>
                    <li>
                        <span>Total success: <strong className='info'>{updateData.updateInfos.filter(s => s.status == UpdateStatus.Success).length}</strong></span>
                    </li>
                    <li>
                        <span>Total fail: <strong className='error'>{updateData.updateInfos.filter(s => s.status == UpdateStatus.Failure).length}</strong></span>
                    </li>
                    <li>
                        <i>Only update fail items will be kept in list, to see full result go to this <a target='_blank' href={updateData.downloadUrl}>link</a></i>
                    </li></>}
            </ul>

        </li>

    </>
}