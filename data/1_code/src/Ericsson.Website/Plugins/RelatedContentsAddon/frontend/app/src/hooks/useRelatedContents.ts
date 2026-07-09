/* eslint-disable @typescript-eslint/no-empty-function */
import {
    useCallback,
    useEffect,
    useState,
} from 'react';

import { toast } from 'react-toastify';

import { useAppContext } from '../context/AppContext';
import {
    PagingModel,
    RelatedInfoModel,
    ReplacementLinkType,
    UpdateReferencesResults,
    ValidationErrorGroup,
} from '../models/common';
import { delayTime } from '../utils/common-helper';

const defaultPageSize = 100;
const emptyPagingRelatedInfo = () => ({ items: [], pageNumber: 1, pageSize: 50, total: 0 } as PagingModel<RelatedInfoModel>);
export type UseRelatedContentsProps = {
    fetchDataApiHandler: (pageNumber: number, pageSize: number) => Promise<PagingModel<RelatedInfoModel>>;
    validateDataApiHandler: () => Promise<UpdateReferencesResults>;
    replaceDataApiHandler: () => Promise<UpdateReferencesResults>;
    validator?: () => void;
    leftContent?: React.ReactNode;
    contentLeftContent?: React.ReactNode;
    contentRightContent?: React.ReactNode;
    mode: ReplacementLinkType
}
export function useRelatedContents({
    fetchDataApiHandler,
    validateDataApiHandler,
    replaceDataApiHandler,
    validator = () => { },
    mode,

}: UseRelatedContentsProps) {
    const { isLoading, setIsLoading } = useAppContext();
    const [ignoreValidationErrors, setIgnoreValidationErrors] = useState<string[]>([]);
    const [isForceUpdate, setIsForceUpdate] = useState(false);
    const [validationGroups, setValidationGroups] = useState<ValidationErrorGroup[]>([])
    const [selectedContents, setSelectedContents] = useState<RelatedInfoModel[]>([]);
    const [pagingRelatedInfo, setPagingRelatedInfo] = useState<PagingModel<RelatedInfoModel>>(emptyPagingRelatedInfo());
    const [pageNumber, setPageNumber] = useState(1);
    const [pageSize, setPageSize] = useState(defaultPageSize);
    const [updateData, setUpdateData] = useState<UpdateReferencesResults>();
    const [showConfirmModal, setShowConfirmModal] = useState(false);


    const getCachePrefix = (mode: ReplacementLinkType) => {
        const cachePrefix = `${mode}_links_paging_data_`;
        return cachePrefix;
    }

    const fetchingContents = async (pageNumber: number, pageSize: number) => {
        try {
            setIsLoading(true);
            const pagingData = await fetchDataApiHandler(pageNumber, pageSize);
            for (let index = 0; index < pagingData.items.length; index++) {
                const element = pagingData.items[index];
                element.index = (pageNumber - 1) * pagingData.pageSize + index;
            }
            setUpdateData(undefined);
            setPagingRelatedInfo(pagingData);

        } catch (error) {
            console.error(error)
        } finally {
            setIsLoading(false);
        }
    }
    useEffect(() => {

    }, [fetchDataApiHandler]);
    const validateReferences = async () => {
        try {
            setIsLoading(true)
            const apiResponse = await validateDataApiHandler();
            setValidationGroups(apiResponse?.validationGroups ?? []);
            await delayTime(200);
            setShowConfirmModal(true);
        }
        finally {
            setIsLoading(false)
        }
    }
    const onSelectChanged = (value: boolean, info: RelatedInfoModel) => {
        let newSelectedContents = selectedContents;
        if (!value) {
            newSelectedContents = newSelectedContents.filter(s => s.contentLink != info.contentLink);
        } else {
            newSelectedContents.push(info)
        }
        setSelectedContents([...newSelectedContents]);
    }

    const isSameInfo = (info1: RelatedInfoModel, info2: RelatedInfoModel) => {
        return info1.contentLink == info2.contentLink;
    }

    const isSelectAll = () => {
        return pagingRelatedInfo.items.every(s => selectedContents.some(s1 => isSameInfo(s1, s)));
    }
    const onToggleSelectAll = () => {
        const shouldDeSelectAll = isSelectAll();
        setSelectedContents(selectedContents => {
            selectedContents = selectedContents.filter(s => pagingRelatedInfo.items.every(s1 => !isSameInfo(s, s1)));
            if (shouldDeSelectAll) {
                return selectedContents;
            }
            selectedContents.push(...pagingRelatedInfo.items)
            return selectedContents;
        })
    }
    const onPageNumberChange = async (pageNumber: number) => {
        setPageNumber(pageNumber);
        await fetchingContents(pageNumber, pageSize)
    }

    const onPageSizeChange = async (pageSize: number) => {
        const defaultPageNumber = 1;
        setPageNumber(defaultPageNumber);
        setPageSize(pageSize);
        console.log('fetching content for ', defaultPageNumber, pageSize)
        await fetchingContents(defaultPageNumber, pageSize)
    }

    const replaceLinks = async () => {
        try {
            setIsLoading(true)
            if (typeof validator == "function") {
                validator();
            }

            const apiResponse = await replaceDataApiHandler();
            if (!apiResponse.isSuccess) {
                toast.error('An error occurred while sending the request. See details in list selected items.');
            } else {
                toast.info('Request sent successfully.')
            }
            setUpdateData(apiResponse);

        } finally {
            setIsLoading(false)
        }
    }
    const onIgnoreValidationErrorsChanged = (isChecked: boolean, id: string) => {
        if (isChecked) {
            setIgnoreValidationErrors([...ignoreValidationErrors, id]);
        } else {
            setIgnoreValidationErrors(ignoreValidationErrors.filter(s => s != id));
        }
    }
    const onForcedUpdateChanged = (isChecked: boolean) => {
        setIsForceUpdate(isChecked);
    }
    const onClearAllSelected = () => {
        setSelectedContents([])
    }

    const resetState = useCallback(() => {
        setUpdateData(undefined);
        setSelectedContents([])
        setPagingRelatedInfo(emptyPagingRelatedInfo());
        setPageNumber(1);
        setPageSize(defaultPageSize)
    }, [])

    useEffect(() => {
        resetState();
    }, [resetState])
    return {
        pageNumber,
        pageSize,
        pagingRelatedInfo,
        selectedContents,
        setSelectedContents,
        onPageNumberChange,
        onPageSizeChange,
        onSelectChanged,
        onToggleSelectAll,
        isForceUpdate,
        ignoreValidationErrors,
        fetchingContents,
        replaceLinks,
        validateReferences,
        showConfirmModal,
        setShowConfirmModal,
        updateData,
        setUpdateData,
        resetState,
        onIgnoreValidationErrorsChanged,
        onForcedUpdateChanged,
        validationGroups,
        onClearAllSelected,
    };
}
