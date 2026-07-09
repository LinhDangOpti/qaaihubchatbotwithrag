/* eslint-disable @typescript-eslint/no-empty-function */
/* eslint-disable @typescript-eslint/no-explicit-any */
import {
    useEffect,
    useState,
} from 'react';

import {
    Button,
    FormControl,
    InputLabel,
    MenuItem,
    Pagination,
} from '@mui/material';
import Select, { SelectChangeEvent } from '@mui/material/Select';

import { useAppContext } from '../context/AppContext';
import {
    PagingModel,
    RelatedInfoModel,
    UpdateReferencesResults,
} from '../models/common';
import { SelectedContent } from './selected-content';

export type RelatedContentProps = {
    pagingRelatedInfo?: PagingModel<RelatedInfoModel>;
    selectedContents?: RelatedInfoModel[];
    updateData?: UpdateReferencesResults;
    maxSelectedItems?: number;
    onSelectChanged?: (value: boolean, info: RelatedInfoModel) => void;
    onToggleSelectAll?: () => void;
    onPageNumberChange?: (pageNumber: number) => Promise<any>;
    onPaginationChange?: (pageNumber: number, pageSize: number) => Promise<any>;
    onPageSizeChange?: (pageSize: number) => Promise<any>;
    fetchDataHandler?: (pageNumber: number, pageSize: number) => Promise<PagingModel<RelatedInfoModel>>;
    onClearAllSelected: () => void;
}
const pageSizes = [10, 50, 100, 200, 300, 500, 800, 1000, 2000, 3000, 5000, 10000]
const RelatedContentsComponent = (props: RelatedContentProps) => {
    const {
        showPreviewDialog,
    } = useAppContext();
    const {
        updateData, pagingRelatedInfo, selectedContents,
        onToggleSelectAll, onSelectChanged,
        onPageNumberChange, onPageSizeChange, onClearAllSelected,
    } = props;

    const [isSelectedAll, setIsSelectedAll] = useState(false);
    const currentPageSelectedItems = selectedContents.filter(s => pagingRelatedInfo.items.some(s1 => s1.contentLink == s.contentLink));

    useEffect(() => {
        const result = pagingRelatedInfo.items.every(r => selectedContents.some(r1 => r.contentLink == r1.contentLink));
        setIsSelectedAll(result)
    }, [pagingRelatedInfo, pagingRelatedInfo?.items.length, selectedContents])
    const getListReferencesClassNames = (pagingRelatedInfo: any[]) => {
        return "hundred-items"
    }

    const _onPageNumberChange = async (event: React.ChangeEvent, pageNumber: number) => {
        onPageNumberChange(pageNumber)
    }

    const _onPageSizeChange = async (event: SelectChangeEvent) => {
        const pageSize = Number.parseInt(event.target.value)
        onPageSizeChange(pageSize);
    };


    return (
        <>
            {<div style={{ display: 'flex', flexDirection: 'column', width: '100%', overflow: 'auto', columnGap: '20px', flex: 1 }}>
                {pagingRelatedInfo?.items.length > 0 && <div style={{ position: 'sticky', display: 'flex', columnGap: '20px' }} className='select-all'>
                    <div className={`info-line-detail ${getListReferencesClassNames(pagingRelatedInfo.items)}`} style={{ width: '50%' }}>
                        <p className={`reference-info`}>
                            <strong>{isSelectedAll ? 'UnSelectAll' : <>You can select up to <strong>{pagingRelatedInfo.items.length - (currentPageSelectedItems.length ?? 0)}</strong> remaining items in current page</>}</strong>
                        </p>
                        <span className='select-area'>
                            <label onClick={(e) => {
                                e.stopPropagation();
                                onToggleSelectAll()
                            }} htmlFor={'select-all'}>
                                <input type='checkbox'
                                    id='select-all'
                                    title='Toggle to select or unselect bulk contents'
                                    defaultValue='false' checked={isSelectedAll} />
                            </label>
                        </span>


                    </div>
                    <div className='info-line-detail' style={{ flex: '1' }}>
                        <p style={{ marginLeft: "20px" }} className={`reference-info`}>
                            <strong>  Total selected Items: <b>{selectedContents?.length ?? 0}</b></strong>
                        </p>
                        {selectedContents?.length > 0 &&
                            <div className='select-area'>
                                <Button variant='contained' size='small' onClick={onClearAllSelected} className='select-area'>
                                    Clear
                                </Button>
                            </div>}
                    </div>
                </div>}
                <div className='list-references-group' style={{ display: 'flex', flexDirection: 'row', columnGap: '20px', overflow: 'unset' }}>
                    <div className='list-references-information'>
                        <div className={`list-references `}>
                            {pagingRelatedInfo?.items.length > 0 && <>

                                <ol className={`list-references-info ${getListReferencesClassNames(pagingRelatedInfo.items)}`}>
                                    {pagingRelatedInfo?.items.map((info, index) => {
                                        const contentIndex = (pagingRelatedInfo.pageNumber - 1) * pagingRelatedInfo.pageSize + index + 1;
                                        const isChecked = selectedContents.some(s => s.contentLink == info.contentLink);
                                        return <li
                                            title={`- Double click to preview content.\n- Id: ${info.contentLink} - language: ${info.language})\n- ${info.treePath.join(' > ')}
                                                            `}
                                            onDoubleClick={() => {
                                                showPreviewDialog(info.contentLink)
                                            }}
                                            onClick={() => {
                                                // setFocusCmsNode(getContentId(info.contentLink))
                                            }} key={`${index}`}>
                                            <div className='info-line-detail'>
                                                <div className="reference-info "><p><b>{contentIndex}. </b>{info.name} - {info.language}</p><small>{info.treePath.join(' > ')}</small></div>
                                                <span className='select-area'>
                                                    <label htmlFor={info.contentLink}>
                                                        <input type='checkbox'
                                                            id={info.contentLink}
                                                            defaultValue='false' checked={isChecked} onChange={(e) => {
                                                                e.stopPropagation();
                                                                onSelectChanged(e.target.checked, info)
                                                            }} />
                                                    </label>

                                                </span>
                                            </div>
                                        </li>
                                    })}
                                </ol></>}
                        </div>
                    </div>

                    <div className='selected-references-information'>
                        <div className='list-references'>
                            {pagingRelatedInfo.items.length > 0 && <>
                                <ol className={`list-references-info ${getListReferencesClassNames(selectedContents)}`}>
                                    {selectedContents.map((info, index) => {
                                        const updateInfo = updateData?.updateInfos?.find(u => u.contentLink == info.contentLink);
                                        return <li key={index}>
                                            <SelectedContent updateInfo={updateInfo} content={info} onUnChecked={() => onSelectChanged(false, info)}></SelectedContent>
                                        </li>
                                    })}
                                </ol>
                            </>}
                        </div>
                    </div>
                </div>

            </div>
            }
            {pagingRelatedInfo?.total > 0 && <div className='related-info-pagination'>
                <div className='pagination-container'>
                    <Pagination color="primary" count={Math.ceil(pagingRelatedInfo.total / pagingRelatedInfo.pageSize)} page={pagingRelatedInfo.pageNumber} onChange={_onPageNumberChange} />
                </div>
                <div className='page-size-container'>
                    <FormControl sx={{ m: 1, width: 100 }} size="small">
                        <InputLabel id="page-size-select-label">Page size</InputLabel>
                        <Select
                            labelId="page-size--select-label"
                            id="page-size--simple-select"
                            value={pagingRelatedInfo.pageSize as any}
                            label="Page size"
                            onChange={_onPageSizeChange}
                        >
                            {pageSizes.map(p => {
                                return <MenuItem value={p}>{p}</MenuItem>
                            })}
                        </Select>
                    </FormControl>
                </div>
            </div>}
        </>
    )
}

export default RelatedContentsComponent;