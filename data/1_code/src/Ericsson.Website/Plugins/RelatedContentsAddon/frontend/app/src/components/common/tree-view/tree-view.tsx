/* eslint-disable react-hooks/exhaustive-deps */
import './styles.css';

/* eslint-disable @typescript-eslint/no-empty-function */
import {
    useEffect,
    useRef,
    useState,
} from 'react';

import TreeView from 'react-accessible-treeview';

import ArticleOutlinedIcon from '@mui/icons-material/ArticleOutlined';
import ChevronRightIcon from '@mui/icons-material/ChevronRight';
import DescriptionOutlinedIcon from '@mui/icons-material/DescriptionOutlined';
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';
import FolderOpenOutlinedIcon from '@mui/icons-material/FolderOpenOutlined';
import HomeOutlinedIcon from '@mui/icons-material/HomeOutlined';
import ImageIcon from '@mui/icons-material/Image';
import { Box } from '@mui/material';

import { ContentTreeDetail } from '../../../models/common';
import {
    ContentTreeApiHelper,
} from '../../../utils/apis/content-tree-api-helper';
import { delayTime } from '../../../utils/common-helper';

function getIcon(contenTreeDetail: ContentTreeDetail) {
    switch (contenTreeDetail.base) {
        case "Block":
            return <ArticleOutlinedIcon></ArticleOutlinedIcon>;
        case "Folder":
            return <FolderOpenOutlinedIcon></FolderOpenOutlinedIcon>;
        case "Image":
            return <ImageIcon></ImageIcon>;
        case "Page":
            return contenTreeDetail.isRoot
                ? <FolderOpenOutlinedIcon></FolderOpenOutlinedIcon>
                : contenTreeDetail.isStartPage
                    ? <HomeOutlinedIcon></HomeOutlinedIcon>
                    : contenTreeDetail.hasChildren
                        ? <FolderOpenOutlinedIcon></FolderOpenOutlinedIcon>
                        : <DescriptionOutlinedIcon></DescriptionOutlinedIcon>;
    }
}

export type TreeItemDetail = {
    name: string;
    id: string;
    parent: string;
}
export type ItemDetail = ContentTreeDetail & {
    name: string;
    children: string[];
    childrenItem: ItemDetail[],
    id: string;
    parent: string | null;
    isBranch: boolean,
    iconType?: string;
    isExpaned: boolean;
    isSelected: boolean;
    isLoaded?: boolean;
}


export type CmsContentTree = {
    onSelectNode?: (node?: ItemDetail) => any;
    onTreeLoaded?: () => any;
    scrollToActive?: boolean;
    activeId?: string;
    focusingId?: string;
    ignoreTreeContentIds?: string[];
}
const defaultRoot = {
    name: "",
    id: "0",
    parent: null,
    isExpaned: true,
    children: ["1"],
} as ItemDetail;
const rootItem = {
    id: "1", name: "Root", base: "Folder", isBranch: true, hasChildren: true,
    isExpaned: false,
    parent: "0", children: [],
} as ItemDetail;
function CommonCmsTreeView({ ignoreTreeContentIds = ['2'], focusingId, activeId, scrollToActive, onSelectNode = () => { }, onTreeLoaded = () => { } }: CmsContentTree) {


    const defaultData = useRef<ItemDetail[]>([{ ...defaultRoot }, { ...rootItem }])

    const loadedAlertElement = useRef<any>(null);
    const [expandedIds, setExpandedIds] = useState<string[]>([]);
    const [selectedIds, setSelectedIds] = useState([]);

    const [data, setData] = useState(defaultData.current);
    const onLoadData = async (element: ItemDetail) => {
        if (element.isLoaded) {
            return;
        }
        if (element.children.length > 0) {
            return;
        }

        const childrenData = await loadDataHandle(element.id);
        element.isLoaded = true;
        await delayTime(250);
        element.children = childrenData.map(m => m.id);
        setData(value => {

            return value.concat(childrenData);
        });
    };

    const onItemSelected = (element: ItemDetail) => {
        if (selectedIds.includes(element.id)) {
            return;
        }
        setSelectedIds([element.id])
        onSelectNode(element as ItemDetail)
    }

    const createBranchNode = (isExpanded: boolean, element: ItemDetail, handleExpand: any) => {
        return isExpanded && element.children.length === 0 ? (
            <>
                <span
                    role="alert"
                    aria-live="assertive"
                    className="visually-hidden"
                >
                    loading...
                </span>
            </>
        ) : (

            <span onClick={(e) => {
                element.isExpaned = !element.isExpaned;
                handleExpand(e)
            }}>
                {isExpanded ? <ExpandMoreIcon /> : <ChevronRightIcon />}
            </span>

        );
    };
    const scrollToActiveNode = (activeId?: string) => {
        if (!activeId) {
            return;
        }
        if (scrollToActive) {
            setTimeout(() => {
                loadedAlertElement.current.querySelector(`#tree-item-id-${activeId}`)?.scrollIntoView({ behavior: "smooth" });
                onTreeLoaded();
            }, 250);
            return;
        }
    }
    useEffect(() => {
        scrollToActiveNode();
    }, [])

    const loadDataHandle = async (nodeId: string) => {
        const children = await ContentTreeApiHelper.loadChildren(nodeId)
        return children.filter(s => !ignoreTreeContentIds.includes(s.contentLink));
    }
    const populateContents = async (activeId?: string) => {

        const initedItems = [...data];

        const getDataForNode = async (nodeId: string, selectIds: string[] = [], activeContentId: string) => {
            const node = initedItems.find(s => s.id == nodeId);
            if (!node) {
                throw new Error(`No node found - ${nodeId}`)
            }
            if (node.id === activeContentId) {
                node.isSelected = true;
            }

            if (selectIds?.includes(node.id)) {
                node.isExpaned = true;
                if (!node.isLoaded) {
                    const apiChildren = await loadDataHandle(node.id);
                    node.isLoaded = true;
                    node.children = apiChildren.map(s => s.id)
                    const newChildren = apiChildren.filter(s => initedItems.every(a => s.id != a.id));
                    initedItems.push(...newChildren);
                }
                const nextNode = node.children.find(m => selectIds.includes(m));
                if (nextNode) {
                    await getDataForNode(nextNode, selectIds, activeContentId);
                }
            }
        }
        const responseData = await ContentTreeApiHelper.getContentTree("1", activeId);
        if (activeId) {
            const paths = responseData?.selectionPath?.map(m => m.contentLink);
            await getDataForNode("1", paths, activeId);
            for (const item of initedItems) {
                item.isSelected = activeId == item.id;
            }

            setData(initedItems);
        }
    }

    useEffect(() => {
        const newExpandedIds = data.filter(s => s.isExpaned).map(s => s.id);
        if (newExpandedIds.some(p => !expandedIds.includes(p))) {
            setExpandedIds(newExpandedIds);
        }

        const newSelectedId = data.find(s => s.isSelected)?.id;
        if (!newSelectedId) {
            setSelectedIds([])
        } else if (!selectedIds.includes(newSelectedId)) {
            setSelectedIds([newSelectedId]);

        }

    }, [data]);

    useEffect(() => {
        console.log('active change', activeId)
        populateContents(activeId).then(s => {
            scrollToActiveNode(activeId)
        })
    }, [activeId])
    return (
        <>
            <div ref={loadedAlertElement} className="tree-content-component">
                <div
                    className="visually-hidden "

                    role="alert"
                    aria-live="polite"
                ></div>
                <TreeView
                    data={data}
                    onLoadData={(data: { element: ItemDetail; }) => onLoadData(data.element as ItemDetail)}
                    propagateSelect
                    togglableSelect
                    propagateSelectUpwards
                    isFocused={true}
                    selectedIds={selectedIds}
                    expandedIds={expandedIds}
                    nodeRenderer={({
                        element,
                        isBranch,
                        isSelected,
                        isExpanded,
                        level,
                        handleSelect,
                        handleExpand,
                        dispatch,
                    }: any) => {

                        const elementDetail = element as ItemDetail;
                        const elementId = `tree-item-id-${element.id}`;
                        const elementTextLength = element.name.length;
                        return (
                            <div
                                title={`Content id: ${elementDetail.contentLink}`}
                                className="tree-item-content"
                                id={elementId}>
                                <div className="item-container">
                                    {isBranch && createBranchNode(isExpanded, elementDetail, handleExpand)}
                                </div>
                                <div className={`${selectedIds.includes(element.id) ? 'selected-item' : ''}`} onClick={(e) => {
                                    onItemSelected(elementDetail);
                                }}>
                                    <Box
                                        sx={{
                                            display: 'flex',
                                            alignItems: 'center',
                                            p: 0.5,
                                            pr: 0,
                                        }}
                                    >
                                        {<Box color="inherit" sx={{ mr: 1 }} >{getIcon(element as any as ContentTreeDetail)}</Box>}
                                        <span style={{ minWidth: (element.name.length > 40 ? `${(element.name.length / 40) * 300}px` : 'unset') }}>{element.name}</span>
                                    </Box>
                                </div>

                            </div>
                        );
                    }}
                />
            </div>
        </>
    );
}

export default CommonCmsTreeView;