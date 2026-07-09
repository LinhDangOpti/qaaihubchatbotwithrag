import * as React from 'react';
/* eslint-disable @typescript-eslint/no-empty-function */
import {
    useEffect,
    useState,
} from 'react';

import {
    FormGroup,
    Slide,
} from '@mui/material';
import { TransitionProps } from '@mui/material/transitions';

import {
    ItemDetail,
    SelectCmsTree,
} from '../components/common';
import CommonCmsTreeView from '../components/common/tree-view/tree-view';
import { FooterActionComponent } from '../components/footer-action';
import RelatedContentsComponent from '../components/related-contents';
import { ReplacementDialogComponent } from '../components/replacement-dialog';
import { useRelatedContents } from '../hooks/useRelatedContents';
import {
    appConstants,
    ContentDataModel,
    ContentInfo,
    ReplacementLinkType,
    UpdateReferencesResults,
} from '../models/common';
import { ContentApiHelper } from '../utils/apis/content-api-helper';
import { ReferencesApiHelper } from '../utils/apis/page-api-helper';

const Transition = React.forwardRef(function Transition(
    props: TransitionProps & {
        children: React.ReactElement<any, any>;
    },
    ref: React.Ref<unknown>,
) {
    return <Slide direction="up" ref={ref} {...props} />;
});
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
const defaultSelectedNode = { id: '1890411' };
export type ReplateInternalLinkProps = {
    showConfirmationModal?: boolean;
    onReplaceLinks: (replaceData: UpdateReferencesResults) => Promise<any>

}
const ReplaceInternalLinksComponent = () => {
    const _onFetchReferences = async (pageNumber: number, pageSize: number) => {
        return await ReferencesApiHelper.getInternalReferences(cmsContext.contentLink, pageNumber, pageSize);
    }
    const _onValidateReferences = async () => {
        return await ReferencesApiHelper.validateInternalLinks({
            forceUpdate: false,
            contentIds: selectedContents.map(s => s.contentLink),
            to: replaceToContent.contentGuid,
            from: cmsContext.contentGuid,
            ignoreValidationErrorIds: [],
            runInScheduleJob: true,
        });
    }

    const _replaceLinks = async () => {
        if (!replaceToContent) {
            throw new Error('Please select content to replace to')
        }
        if (!selectedContents.length) {
            throw new Error("Please select at least one content to replace");
        }
        const replaceData = {
            forceUpdate: isForceUpdate,
            contentIds: selectedContents.map(s => s.contentLink),
            to: replaceToContent.contentGuid,
            from: cmsContext.contentGuid,
            ignoreValidationErrorIds: ignoreValidationErrors,
            runInScheduleJob: true,
        };
        return await ReferencesApiHelper.saveInternalLinks(replaceData);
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
        mode: ReplacementLinkType.internal,
    });
    const [cmsContext, setCmsContext] = useState<ContentDataModel>();
    const [replaceToContent, setReplaceToContent] = useState<ContentDataModel>();
    const [rootInfo, setRootInfo] = useState<ContentInfo>();
    const getSelectedDetail = async (contentId: string) => {
        if (!contentId) {
            setReplaceToContent(undefined);
            return;
        }
        const data = await ContentApiHelper.getContentData(contentId);
        setReplaceToContent(data);
    }
    const updateActiveCmsContext = async (contentId: string) => {
        _resetState();
        if (!contentId) {
            setCmsContext(undefined);
            return;
        }
        const data = await ContentApiHelper.getContentData(contentId);
        setCmsContext(data);
    }

    const _resetState = () => {
        resetState();
        setRootInfo(undefined);
        setReplaceToContent(undefined)
        setCmsContext(undefined)
    }

    useEffect(() => {
        updateActiveCmsContext(defaultSelectedNode.id);
    }, [])
    useEffect(() => {
        getSelectedDetail(rootInfo?.id);
    }, [rootInfo])
    return (
        <>
            <div className='content-body internal-links'>
                <div className='left-content content'>
                    <div className='content-info'>
                        <div className='internal-links-contents'>
                            <CommonCmsTreeView scrollToActive={true} onSelectNode={(node) => {
                                updateActiveCmsContext(node.id)
                            }}></CommonCmsTreeView>
                        </div>
                    </div>
                    <div className='content-action'></div>
                </div>
                <div className='right-content content'>
                    {<div className='content-info'>
                        <div className='summary-information'>
                            <div className="description-left">
                                <h4>Related Information: <button
                                    type="button"
                                    style={{ fontSize: '1rem' }}
                                    className="common-button"
                                    disabled={!cmsContext?.contentLink}
                                    onClick={() => {
                                        fetchingContents(pageNumber, pageSize);
                                    }}
                                >Generate</button>
                                </h4>
                                <FormGroup>
                                    {<>
                                        <p style={{ color: 'red', fontWeight: 'bold' }} className={`reference-info`}>⚠️ Using <small><a rel='noopener noreferrer' target='_blank' href={appConstants.scheduleJobLink}>Schedule Job</a></small> to replace links, no limitation updates allowed per request!</p>
                                    </>}
                                </FormGroup>
                                <ol>
                                    {cmsContext && <li>
                                        <span>Selected content: <strong onClick={() => {
                                        }}> "{cmsContext.name} - {cmsContext.contentLink}"</strong>
                                        </span>
                                    </li>}
                                    <li>
                                        <span>Total references to content <i style={{ fontSize: "13px" }}>(content which will be updated)</i>: <strong>{pagingRelatedInfo?.total ?? 0}</strong></span>
                                    </li>
                                    {pagingRelatedInfo.total > 0 && <li><span>Total selected items: <b>{selectedContents.length}/{pagingRelatedInfo.total}</b></span></li>}
                                </ol>

                            </div>
                            <div className='description-right'>
                                <h4>Selected Information:</h4>
                                {updateData?.validationGroups?.length > 0 &&
                                    <p style={{ color: 'red', fontWeight: 'bold' }} className={`reference-info`}>
                                        ⚠️ There are some validation errors, you can "Force Update" or "Select Validation To Skips" in replace popup after you click "Replace" button:</p>}
                                <ul>
                                    <li>
                                        <div className="heading" style={{ display: "flex", columnGap: "10px" }}>

                                            <span>Replace to: </span>
                                            <div className="content-tree-selector">
                                                <SelectCmsTree onSelectNode={(node) => {
                                                    if (node) {
                                                        setRootInfo(node);
                                                    }

                                                }} openNode={rootInfo as ItemDetail}></SelectCmsTree>
                                            </div>
                                        </div>

                                        <div className='selector-info'>
                                            <ul className="selector-input">
                                                {replaceToContent && <div>
                                                    {replaceToContent.hasTemplate && <li> <span>Public Url: <strong>
                                                        <a href={replaceToContent.publicUrl}>{replaceToContent.name}</a>
                                                    </strong></span>
                                                    </li>}

                                                    <li> <span>Content Information: <strong>
                                                        <p>Name: {replaceToContent.name} - Id: {replaceToContent.contentLink} - Template:{replaceToContent.contentTypeName}</p>
                                                    </strong></span>
                                                    </li>
                                                </div>}
                                                {!replaceToContent && <li>No item is selected!</li>}
                                            </ul>
                                        </div>

                                    </li>

                                </ul>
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
                                disabled={!replaceToContent || !selectedContents.length} onClick={validateReferences}
                                className='replace-reference common-button'>Save Config</button>
                        </FooterActionComponent>

                    </div>
                </div>

            </div>
            {cmsContext && replaceToContent && <ReplacementDialogComponent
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
                replaceFrom={cmsContext.name}
                replaceTo={replaceToContent.name}
            />}
        </>
    )
}

export default ReplaceInternalLinksComponent;
