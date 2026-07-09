import * as React from 'react';
import { useState } from 'react';

import { toast } from 'react-toastify';

import {
    FormControlLabel,
    FormGroup,
    FormLabel,
    Radio,
    RadioGroup,
    Slide,
    TextField,
} from '@mui/material';
import { TransitionProps } from '@mui/material/transitions';

import { ItemDetail } from '../components/common';
import { FooterActionComponent } from '../components/footer-action';
import RelatedContentsComponent from '../components/related-contents';
import { ReplacementDialogComponent } from '../components/replacement-dialog';
import { UpdateResultComponent } from '../components/update-result-component';
import { useAppContext } from '../context/AppContext';
import { useRelatedContents } from '../hooks/useRelatedContents';
import {
    appConstants,
    RelatedInfoModel,
    ReplacementLinkType,
    ReplacementMode,
    ValidationErrorGroup,
} from '../models/common';
import { ReferencesApiHelper } from '../utils/apis/page-api-helper';

export type ContextMixi = {
    parentLink: string,
    language: string,
    publicUrl: string,
    editablePreviewUrl: string,
    dataType: string,
    hasTemplate: true,
    uri: string,
    previewUrl: string,
    name: string,
    version: number,
    type: string,
    id: string,
    contentGuid: string,
    key: string;
}
export type ContextState = {
    previous: ContextMixi;
    current: ContextMixi;
}

export type ReplaceExternalLinksProps = {
    relatedInfo: RelatedInfoModel[];
    selectedContents: RelatedInfoModel[];
    ignoreValidationErrors: string[];
    isForceUpdate: boolean;
    validationGroups: ValidationErrorGroup[];
}
const Transition = React.forwardRef(function Transition(
    props: TransitionProps & {
        children: React.ReactElement<any, any>;
    },
    ref: React.Ref<unknown>,
) {
    return <Slide direction="up" ref={ref} {...props} />;
});
const ReplaceExternalLinksComponent = () => {
    const { setIsLoading } = useAppContext();
    const [replaceFromUrl, setReplaceFromUrl] = useState<string>('');
    const [replaceToUrl, setReplaceToUrl] = useState<string>('');
    const [isInvalidFromUrl, setIsInvalidFromUrl] = useState(false);
    const [isInvalidToUrl, setIsInvalidToUrl] = useState(false);
    const [replacementMode, setReplacementMode] = useState(ReplacementMode.FullMatch);
    const [generateRootNode, setGenerateRootNode] = useState<ItemDetail>();
    const canGenerate = !isInvalidFromUrl;

    const _onFetchReferences = async (pageNumber: number, pageSize: number) => {
        if (!isValidUrl(replaceFromUrl)) {
            toast.error('Invalid URL format. Please enter a valid URL.');
            return;
        }
        const pagingData = await ReferencesApiHelper.getExternalReferences(replaceFromUrl, pageNumber, pageSize, replacementMode, generateRootNode?.id);
        return pagingData;
    }
    const _onValidateReferences = async () => {
        validateInput();
        const apiResponse = await ReferencesApiHelper.validateExternalLinks({
            forceUpdate: false,
            contentIds: selectedContents.map(s => s.contentLink),
            from: replaceFromUrl,
            to: replaceToUrl,
            ignoreValidationErrorIds: [],
            replacementMode: replacementMode,
            runInScheduleJob: true,
        });
        return apiResponse;
    }
    const _replaceLinks = async () => {
        validateInput();
        const replaceData = {
            forceUpdate: isForceUpdate,
            contentIds: selectedContents.map(s => s.contentLink),
            to: replaceToUrl,
            from: replaceFromUrl,
            ignoreValidationErrorIds: ignoreValidationErrors,
            replacementMode: replacementMode,
            runInScheduleJob: true,

        }
        const apiResponse = await ReferencesApiHelper.saveExternalLinksConfig(replaceData);
        return apiResponse;
    }

    const {
        selectedContents, pagingRelatedInfo,
        pageNumber, pageSize,
        isForceUpdate, ignoreValidationErrors,
        fetchingContents, replaceLinks, validateReferences,
        onPageNumberChange, onPageSizeChange, onSelectChanged,
        onToggleSelectAll, onForcedUpdateChanged, onIgnoreValidationErrorsChanged,
        showConfirmModal, setShowConfirmModal, validationGroups,
        resetState, updateData,
        onClearAllSelected,
    } = useRelatedContents({
        fetchDataApiHandler: _onFetchReferences,
        replaceDataApiHandler: _replaceLinks,
        validateDataApiHandler: _onValidateReferences,
        mode: ReplacementLinkType.external,
    });
    const isValidUrl = (url: string) => {
        const urlRegex = /^https?:\/\/([\w-]+\.)+[\w-]{2,}(\/[^\s?#]*)?(\?[^\s#]*)?(#[^\s]*)?$/i;
        return urlRegex.test(url);
    }

    const validateInput = () => {
        if (!replaceFromUrl || isInvalidFromUrl) {
            throw new Error('Please enter valid from url!')
        }
        if (!replaceToUrl || isInvalidToUrl) {
            throw new Error('Please enter valid to url!')
        }
        if (replaceToUrl.toLocaleLowerCase() == replaceFromUrl.toLocaleLowerCase()) {
            throw new Error('From link and to link can not be the same!')
        }
        if (!selectedContents.length) {
            throw new Error("Please select at least one content to replace");
        }
    }



    return (
        <>
            <div className='content-body external-links'>
                <div className='right-content content'>
                    {<div className='content-info'>
                        <div className='summary-information'>
                            <div className="description-left">
                                <FormGroup>
                                    <h4 style={{ height: '50px' }}>Related Information:
                                        <button
                                            disabled={!canGenerate}
                                            title='Click to generate references, Make sure to enter valid from url'
                                            className="common-button"
                                            onClick={() => {
                                                fetchingContents(pageNumber, pageSize);
                                            }}
                                        >Generate</button>

                                        {!canGenerate && <span style={{ fontSize: '12px', color: 'red' }}>(Make sure input replace from url!)</span>}
                                    </h4>
                                </FormGroup>

                                <div style={{ display: 'flex', rowGap: '10px', flexDirection: 'column' }}>
                                    <FormGroup>
                                        <TextField
                                            label="Replace from url"
                                            id="outlined-size-small"
                                            size="small"
                                            value={replaceFromUrl}
                                            onChange={(e) => {
                                                setReplaceFromUrl(e.target.value);
                                                setIsInvalidFromUrl(!isValidUrl(e.target.value));
                                            }}
                                        />
                                        {isInvalidFromUrl && <p className='error' >⚠️ Please enter valid from url!</p>}
                                    </FormGroup>
                                    <FormGroup>
                                        <div>Explain url: <strong>https://ericsson.com/test-path?queryString=1#hash</strong>
                                            <ul>
                                                <li> <strong>Host and Path : <i>https://ericsson.com</i> -  path : <i>/test-path</i></strong></li>
                                                <li>
                                                    <strong>Query string and Hash : <i>?queryString=1</i>- hash : <i>#hash</i></strong>
                                                </li>

                                            </ul>
                                        </div>
                                    </FormGroup>
                                    <FormGroup>
                                        {<>
                                            <p style={{ color: 'red', fontWeight: 'bold' }} className={`reference-info`}>⚠️ Using <small><a rel='noopener noreferrer' target='_blank' href={appConstants.scheduleJobLink}>Schedule Job</a></small> to replace links, no limitation updates allowed per request!</p>
                                        </>}
                                    </FormGroup>
                                    {pagingRelatedInfo?.items.length > 0 && <div>
                                        <p>Total references to content <i style={{ fontSize: "13px" }}>(content which will be updated)</i>: <strong>{pagingRelatedInfo?.total ?? 0}</strong></p>
                                        <p>Total selected items: <b>{selectedContents.length}/{pagingRelatedInfo.total}</b></p>

                                    </div>}
                                    <UpdateResultComponent updateData={updateData} />
                                </div>

                            </div>
                            <div className='description-right'>
                                <h4 style={{ height: '50px' }}>Selected Information:</h4>
                                <div className="heading">
                                    <FormGroup>
                                        <TextField
                                            label="Replace to url"
                                            id="outlined-size-small"
                                            size="small"
                                            value={replaceToUrl}
                                            onChange={(e) => {
                                                setReplaceToUrl(e.target.value);
                                                setIsInvalidToUrl(!isValidUrl(e.target.value));
                                            }}
                                        />
                                        {isInvalidToUrl && <p className='error'>⚠️ Please enter valid url!</p>}
                                    </FormGroup>

                                </div>
                                <div style={{ display: 'flex', rowGap: '10px', flexDirection: 'column' }}>
                                    <FormGroup sx={{ marginTop: '10px' }}>
                                        <FormLabel id="radio-buttons-group-label">Replace mode (<strong>the filter mode will applied to both searching and replacing function</strong>)</FormLabel>
                                        <RadioGroup
                                            aria-labelledby="radio-buttons-group-label"
                                            value={replacementMode}
                                            onChange={(e) => {
                                                setReplacementMode(e.target.value as ReplacementMode);
                                            }}
                                            name="radio-buttons-group"
                                            sx={{ display: 'flex', flexDirection: 'row', columnGap: '10px' }}
                                        >
                                            <FormControlLabel value={ReplacementMode.FullMatch} control={<Radio />} label="Full match" />
                                            <FormControlLabel value={ReplacementMode.MatchUrlPathOnly} control={<Radio />} label="Host and path match" />
                                            <FormControlLabel value={ReplacementMode.StartsWith} control={<Radio />} label="Prefix match" />
                                        </RadioGroup>
                                        <ul>

                                            {replacementMode == ReplacementMode.StartsWith && <li> Start with mode: <p className='error'>⚠️ Replace match part of content to new value</p>
                                                <ul>
                                                    <li>Origin url: <strong>https://ericsson.com/test?queryString=1</strong></li>
                                                    <li>Replace from: <strong>https://ericsson.com</strong> to <strong>https://ericsson-replace.com</strong></li>
                                                    <li>Replace result: <strong>https://ericsson-replace.com/test?queryString=1</strong></li>
                                                </ul>
                                            </li>}
                                            {replacementMode == ReplacementMode.MatchUrlPathOnly && <li>
                                                Match host and path only mode:
                                                <p className='error'>⚠️ Only replace exactly host and path of link!</p>
                                                <p><i>(Querystring and hash will be kept as before replacing.)</i></p>
                                                <ul>
                                                    <li>Origin url: <strong>https://ericsson.com/test-path?queryString=1</strong></li>
                                                    <li>Replace from: <strong>https://ericsson.com/test-path?test</strong> to <strong>https://ericsson-replace.com</strong></li>
                                                    <li>Replace result: <strong>https://ericsson-replace.com/test-path/test?queryString=1</strong></li>
                                                </ul>
                                            </li>}

                                            {replacementMode == ReplacementMode.FullMatch && <li> Full match mode:
                                                <p className='error'>⚠️ Only replace exactly link!</p>
                                                <p> - Including <i>query string - ?searchText=text</i> and <i>hash - #123</i> </p>
                                                <ul>
                                                    <li>Origin url : <strong>https://ericsson.com/test-path?queryString=1#123</strong></li>
                                                    <li>Identical url: <strong>https://ericsson.com/test-path?queryString=1#123</strong></li>
                                                    <li>Different url: <strong>https://ericsson.com/test-path?queryString=1#1234</strong></li>
                                                </ul>
                                            </li>}
                                        </ul>
                                    </FormGroup>

                                </div>
                            </div>
                        </div>

                        <RelatedContentsComponent selectedContents={selectedContents}
                            onClearAllSelected={onClearAllSelected}
                            onPageNumberChange={onPageNumberChange}
                            onPageSizeChange={onPageSizeChange}
                            onSelectChanged={onSelectChanged}
                            onToggleSelectAll={onToggleSelectAll}
                            pagingRelatedInfo={pagingRelatedInfo}
                            updateData={updateData}
                        />

                    </div>}
                    <div className='content-action'>
                        <FooterActionComponent >
                            <button title="Must select replacement node and references"
                                disabled={isInvalidToUrl || !selectedContents.length} onClick={validateReferences}
                                className='replace-reference common-button'>Save Config</button>
                        </FooterActionComponent>

                    </div>

                </div>

            </div>
            {isValidUrl(replaceToUrl) && selectedContents?.length > 0 && <ReplacementDialogComponent
                ignoreValidationErrors={ignoreValidationErrors}
                onIgnoreValidationErrorsChanged={onIgnoreValidationErrorsChanged}
                isForceUpdate={isForceUpdate}
                onForceUpdateChanged={onForcedUpdateChanged}
                validationGroups={validationGroups}
                selectedContents={selectedContents}
                showModal={showConfirmModal}
                onCloseModal={() => {
                    setShowConfirmModal(false)
                }}
                onSubmit={() => {
                    replaceLinks();
                    setShowConfirmModal(false)
                }}
                replaceFrom={replaceFromUrl}
                replaceTo={replaceToUrl}
            />}

        </>
    )
}

export default ReplaceExternalLinksComponent;
