/* eslint-disable @typescript-eslint/no-empty-function */
import { useState, useEffect } from "react";
import { getContentTree } from "../../../utils/apis/api-helper";
import { loadChildren } from "../../../utils/contents/content-helper";
import CustomTreeView, { ItemDetail } from "../tree-view/tree-view";

export type CmsContentTreeProps = {
    activeId?: string;
    onSelectNode?: (node?: ItemDetail) => any;
    onTreeLoaded?: () => any;
    scrollToActive?: boolean;
}
export const CmsTreeView = (props: CmsContentTreeProps) => {
    const { activeId = "1", onSelectNode, onTreeLoaded = () => { }, scrollToActive = true } = props;
    const [data, setData] = useState<ItemDetail[]>([]);
    const rootItem = {
        id: "1", name: "Root", base: "Folder", isBranch: true, hasChildren: true,
        parent: "0", children: [] as string[],
    } as ItemDetail;

    const initedItems = [rootItem];
    const getDataForNode = async (node: ItemDetail, selectIds: string[] = [], activeContentId: string) => {
        if (node.id === activeContentId) {
            node.isSelected = true;
            return;
        }

        if (selectIds?.includes(node.id)) {
            node.isExpaned = true;
            const children = await loadChildren(node);
            initedItems.push(...children);

            const nextNode = children.find(m => selectIds.includes(m.id));
            if (nextNode) {
                await getDataForNode(nextNode, selectIds, activeContentId);
            }
        }
    }

    useEffect(() => {
        getContentTree("1", activeId).then(async data => {
            if (data) {
                if (activeId) {
                    const paths = data.selectionPath?.map(m => m.contentLink);
                    await getDataForNode(rootItem, paths, activeId);
                }

                setData(initedItems);
            }
        })
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, [])

    if (!data.length) {
        return <></>
    }

    return <CustomTreeView scrollToActive={scrollToActive} onTreeLoaded={onTreeLoaded} onSelectNode={onSelectNode} initialData={data} loadDataHandle={loadChildren}></CustomTreeView>
}

export default CmsTreeView;