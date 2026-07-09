import {
    useEffect,
    useState,
} from 'react';

import {
    RelatedInfoModel,
    UpdateContentInfo,
    UpdatePropInfo,
    UpdateStatus,
    ValidationError,
} from '../models/common';

export type RelatedInfo = {
    content: RelatedInfoModel,
    updateInfo?: UpdateContentInfo,
    onUnChecked: () => any,
}
export const SelectedContent = (props: RelatedInfo) => {
    const [showUpdateResult, setShowUpdateResult] = useState<boolean>(false);
    const [validationErrors, setValidationErrors] = useState<ValidationError[]>([]);
    useEffect(() => {
        setValidationErrors(props?.updateInfo?.validationErrors?.filter(s => !s.isSkipped) || [])
    }, [props?.updateInfo?.validationErrors])
    if (!props) {
        return <></>
    }
    const onToggleUpdateResult = () => {
        setShowUpdateResult(!showUpdateResult && !!updateInfo)
    }
    const { content, updateInfo, onUnChecked } = props;
    const renderPropInfo = (prop: UpdatePropInfo, index: number) => {
        const isFail = prop.status == UpdateStatus.Failure
        const className = isFail ? "fail" : "success";
        return <li className={className} key={index}>{prop.propertyName}: {isFail ? prop.message : `${prop.totalChanges} changes`}</li>
    }

    const isUpdateError = updateInfo?.status == UpdateStatus.Failure;
    const isUpdateSuccess = updateInfo?.status == UpdateStatus.Success;
    const updateClass = isUpdateError ? 'update update-error' : isUpdateSuccess ? 'update update-success' : ''
    const renderContentInfo = (info: RelatedInfoModel) => {
        return <div className='info-line-detail'>
            <div className="reference-info " onClick={onToggleUpdateResult}>
                <p>{info.name} - {info.language} {updateInfo ? `(${isUpdateSuccess ? "Success" : "Error"})` : ''}</p><small>{info.treePath.join(' > ')}</small>
            </div>
            <span className='select-area'>
                <input type='checkbox' defaultValue='true' checked={true} onChange={onUnChecked} />
            </span>
        </div>
    }

    return <div className={`selected-info ${updateClass}`} >
        {renderContentInfo(content)}
        {showUpdateResult && updateInfo && <div className='update-data-container'>
            {updateInfo.message && <ul>
                <li>
                    <p className='summary-message'>{updateInfo.message}</p>
                </li>
            </ul>}
            {validationErrors?.length > 0 && <div className='properties-result'>
                <span className='title'>Validation results:</span>

                <ul className='update-data-list'>
                    {validationErrors.map((prop, index) => {
                        return <li className={'fail'} key={index}>{prop.propertyName}: {prop.errorMessage}</li>
                    })}
                </ul>
            </div>}
            {updateInfo.properties?.length > 0 && <div className='properties-result'>
                <span className='title'>Properties update results:</span>

                <ul className='update-data-list'>
                    {updateInfo.properties.map((prop, index) => {
                        return renderPropInfo(prop, index)
                    })}
                </ul>
            </div>}
            {updateInfo.customProperties?.length > 0 && <div className='properties-result custom-properties'>
                <span className='title'>Custom properties update results:</span>
                <ul className='update-data-list'>
                    {updateInfo.customProperties.map((prop, index) => {
                        const isFail = prop.status == UpdateStatus.Failure
                        const className = isFail ? "fail" : "success";
                        return <li className={className}
                            key={index}>
                            {prop.propertyName}: {isFail ? prop.message : `${prop.totalChanges} changes`}
                            <ul className='custom-properties-nested'>
                                {updateInfo.properties.map((prop, index) => {
                                    return renderPropInfo(prop, index)
                                })}
                            </ul>
                        </li>
                    })}
                </ul>
            </div>}
        </div>}
    </div>
}