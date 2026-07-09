/* eslint-disable @typescript-eslint/no-empty-function */
import { ValidationErrorGroup } from '../models/common';

export type ValidationComponentProps = {
    isForceUpdate: boolean;
    onForceUpdateChanged: (value: boolean) => void;
    validationGroups: ValidationErrorGroup[];
    ignoreValidationErrors: string[];
    onIgnoreValidationErrorsChanged: (isChecked: boolean, value: string) => void;
}
export const ValdationComponent = (props: ValidationComponentProps) => {
    const {
        isForceUpdate,
        validationGroups,
        onForceUpdateChanged = () => { },
        ignoreValidationErrors, onIgnoreValidationErrorsChanged = () => { },
    } = props;
    return <>
        <h4>Update Configuration</h4>
        {isForceUpdate && <p style={{ color: 'red', fontWeight: 'bold' }}>
            ⚠️ All validation errors will be skipped!</p>}

        {validationGroups?.length > 0 &&
            <p style={{ color: 'red', fontWeight: 'bold' }} className={`reference-info`}>
                ⚠️ There are some validation errors, you can "Force Update" or "Select Validation To Skips" bellow:</p>}
        <div style={{ color: 'red' }} className='info-line-detail'>
            <span >
                <input type='checkbox'
                    checked={isForceUpdate}
                    onChange={(e) => {
                        onForceUpdateChanged(e.target.checked);
                    }}
                    id='skip-validation'
                    defaultValue='false' />
            </span>

            <span className={`reference-info`}>
                <label htmlFor='skip-validation'>
                    <span title='Consider to use this option, it will skip all validations of content'>
                        <strong >"Force update"</strong> Content
                    </span>
                </label>
            </span>


        </div>

        {validationGroups?.length > 0 &&
            <div >
                <strong>Select list validation should skips when updating contents</strong>
                <ol>
                    {validationGroups.map((info, index) => {
                        return <li style={{ margin: '10px' }} key={index}>
                            <strong>{info.contentTypeName}</strong>
                            <ul>
                                {info.errors.map((error, index) => {
                                    return <li style={{ display: 'flex', columnGap: '20px' }} key={index}>
                                        <input style={{ margin: '10px' }} type='checkbox'
                                            id={error.propertyName}
                                            defaultValue='false' checked={ignoreValidationErrors.includes(error.id)} onChange={(e) => {
                                                e.stopPropagation();
                                                onIgnoreValidationErrorsChanged(e.target.checked, error.id);
                                            }} />
                                        <label htmlFor={error.propertyName}>
                                            {error.propertyName}: {error.errorMessage}
                                        </label>
                                    </li>
                                })}
                            </ul>
                        </li>
                    })}
                </ol>
            </div>
        }
    </>
}