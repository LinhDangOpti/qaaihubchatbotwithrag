/* eslint-disable @typescript-eslint/no-empty-function */
import { useRef, useState, useEffect } from "react";
import { AiOutlineLoading } from "react-icons/ai";
import TreeView from "react-accessible-treeview";
import "./styles.css";
import ExpandMoreIcon from '@mui/icons-material/ExpandMore';
import ChevronRightIcon from '@mui/icons-material/ChevronRight';
import { Box, Typography } from "@mui/material";
import PhotoSizeSelectActualIcon from '@mui/icons-material/PhotoSizeSelectActual';
import FolderOpenOutlinedIcon from '@mui/icons-material/FolderOpenOutlined';
import InsertDriveFileOutlinedIcon from '@mui/icons-material/InsertDriveFileOutlined';
import HomeOutlinedIcon from '@mui/icons-material/HomeOutlined';
import SlowMotionVideoOutlinedIcon from '@mui/icons-material/SlowMotionVideoOutlined';
import ViewCompactAltOutlinedIcon from '@mui/icons-material/ViewCompactAltOutlined';
import { ContentTreeDetail } from "../../../models/common";
import { delayTime } from "../../../utils/common-helper";

function getIcon(contenTreeDetail: ContentTreeDetail) {
    switch (contenTreeDetail.base) {
        case "Block":
            return <ViewCompactAltOutlinedIcon></ViewCompactAltOutlinedIcon>;
        case "Folder":
            return <FolderOpenOutlinedIcon></FolderOpenOutlinedIcon>;
        case "Image":
            return <PhotoSizeSelectActualIcon></PhotoSizeSelectActualIcon>;
        case "Page":
            return contenTreeDetail.isRoot
                ? <FolderOpenOutlinedIcon></FolderOpenOutlinedIcon>
                : contenTreeDetail.isStartPage
                    ? <HomeOutlinedIcon></HomeOutlinedIcon>
                    : contenTreeDetail.hasChildren
                        ? <FolderOpenOutlinedIcon></FolderOpenOutlinedIcon>
                        : <InsertDriveFileOutlinedIcon></InsertDriveFileOutlinedIcon>;
        case "video":
            return <SlowMotionVideoOutlinedIcon></SlowMotionVideoOutlinedIcon>;
        default:
            return <InsertDriveFileOutlinedIcon></InsertDriveFileOutlinedIcon>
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
}
const defaultRoot = {
    name: "",
    id: "0",
    parent: null,
    children: [] as string[],
} as ItemDetail;

export type CmsContentTree = {
    initialData: ItemDetail[];
    loadDataHandle: (node: ItemDetail) => Promise<ItemDetail[]>;
    onSelectNode?: (node?: ItemDetail) => any;
    onTreeLoaded?: () => any;
    scrollToActive?: boolean;
}
function CustomTreeView({ scrollToActive, initialData, loadDataHandle = () => Promise.resolve([]), onSelectNode = () => { }, onTreeLoaded = () => { } }: CmsContentTree) {
    const loadedAlertElement = useRef<any>(null);
    const rootNode = { ...defaultRoot } as ItemDetail;
    const selectedInitItem = initialData.find(m => m.isSelected);
    const [selectedItem, setSelectedItem] = useState(selectedInitItem);
    rootNode.children = [];
    initialData.forEach(d => {
        if (!d.parent || d.parent === defaultRoot.id) {
            rootNode.children.push(d.id)
        }
    });
    const [data, setData] = useState([rootNode, ...initialData]);

    const onLoadData = async (element: ItemDetail) => {
        if (element.children.length > 0) {
            return;
        }

        const childrenData = await loadDataHandle(element);
        await delayTime(250);
        element.children = childrenData.map(m => m.id);
        setData(value => {
            return value.concat(childrenData);
        });
    };

    const onItemSelected = (element: ItemDetail) => {
        if (selectedItem?.id === element.id) {
            setSelectedItem(undefined);
        } else {
            setSelectedItem(element);

        }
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
                <AiOutlineLoading
                    aria-hidden={true}
                    className="loading-icon"
                />
            </>
        ) : (

            <span onClick={handleExpand}>
                {isExpanded ? <ExpandMoreIcon /> : <ChevronRightIcon />}
            </span>

        );
    };

    useEffect(() => {
        if (selectedInitItem && scrollToActive) {
            setTimeout(() => {
                document.querySelector(`#tree-item-id-${selectedInitItem.id}`)?.scrollIntoView({ behavior: "smooth" });
                onTreeLoaded();
            }, 250);
            return;
        }
        onTreeLoaded();
    }, [])

    return (
        <>
            <div className="tree-content-component">
                <div
                    className="visually-hidden "
                    ref={loadedAlertElement}
                    role="alert"
                    aria-live="polite"
                ></div>
                <TreeView
                    data={data}
                    onLoadData={(data: { element: ItemDetail; }) => onLoadData(data.element as ItemDetail)}
                    propagateSelect
                    togglableSelect
                    propagateSelectUpwards
                    defaultExpandedIds={data.filter(m => m.isExpaned).map(m => m.id)}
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

                        return (
                            <div className="tree-item-content"
                                id={`tree-item-id-${element.id}`}
                                style={{ marginLeft: 40 * (level - 1) }}
                            >
                                <div className="item-container">
                                    {isBranch && createBranchNode(isExpanded, element as ItemDetail, handleExpand)}
                                </div>
                                <div className={`${selectedItem?.id === element.id ? 'selected-item' : ''}`} onClick={(e) => {
                                    onItemSelected(element as ItemDetail);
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
                                        <Typography variant="body2" sx={{ fontWeight: 'inherit', flexGrow: 1 }}>
                                            {element.name}
                                        </Typography>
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

export default CustomTreeView;