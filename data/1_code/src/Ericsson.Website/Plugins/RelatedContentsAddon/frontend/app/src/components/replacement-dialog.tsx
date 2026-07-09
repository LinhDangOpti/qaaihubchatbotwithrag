import {
    Button,
    Dialog,
    DialogActions,
    DialogContent,
    DialogTitle,
} from '@mui/material';

import {
    RelatedInfoModel,
    ValidationErrorGroup,
} from '../models/common';

type ReplacementDialogProps = {
    onCloseModal: () => any;
    showModal: boolean;
    replaceFrom: string;
    replaceTo: string;
    onSubmit: () => any;
    isForceUpdate: boolean;
    onForceUpdateChanged: (value: boolean) => void;
    validationGroups: ValidationErrorGroup[];
    ignoreValidationErrors: string[];
    onIgnoreValidationErrorsChanged: (isChecked: boolean, value: string) => void;
    selectedContents: RelatedInfoModel[];

}
export const ReplacementDialogComponent = (props: ReplacementDialogProps) => {
    const { onSubmit, onCloseModal, showModal, replaceFrom, replaceTo } = props;
    const { validationGroups, isForceUpdate,
        ignoreValidationErrors, selectedContents, onForceUpdateChanged, onIgnoreValidationErrorsChanged } = props;
    return <>
        <Dialog PaperProps={{ sx: { minWidth: "90vw", height: "90vh" } }} onClose={onCloseModal} open={showModal}>
            <DialogTitle>
                <div style={{ display: 'flex', justifyContent: 'space-between' }}>
                    <h3>Do you want to replace from <strong>"{replaceFrom}"</strong> to <strong>"{replaceTo}"</strong>?</h3>
                </div>
            </DialogTitle>
            <DialogContent sx={{ height: "90vh" }}>
                <div className='form-group' style={{ marginTop: "10px" }}>
                    <>

                        <div style={{ display: 'flex', flexDirection: 'row', columnGap: '10px' }}>
                            <div style={{ flex: '1' }} >
                                <h4>Replacement will apply for those contents (<strong>{selectedContents.length}</strong>):</h4>
                                <ol>
                                    {selectedContents.map((info, index) => {
                                        return <li style={{ margin: '10px' }} key={index}>{info.name} - {info.language} ({info.contentTypeName})</li>
                                    })}
                                </ol>
                            </div>

                            <div style={{ maxWidth: '50%', width: '50%' }}>
                                <>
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
                                                                            onIgnoreValidationErrorsChanged(e.target.checked, error.id)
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
                            </div>

                        </div>

                    </>
                </div>
            </DialogContent>
            <DialogActions>
                <div>
                    <Button sx={{ margin: "10px" }} variant="contained" onClick={() => {
                        onSubmit();
                    }}>Ok</Button>
                    <Button sx={{ margin: "10px" }} variant="outlined" onClick={() => {
                        onCloseModal();
                    }}>Cancel</Button>
                </div>
            </DialogActions>

        </Dialog>
    </>
}