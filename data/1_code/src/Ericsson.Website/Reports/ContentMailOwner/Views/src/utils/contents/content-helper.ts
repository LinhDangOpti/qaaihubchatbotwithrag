import { ItemDetail } from "../../components/common/tree-view/tree-view";
import { ContentTreeDetail } from "../../models/common";
import { getContentTree } from "../apis/api-helper";

export const convertResponseToDetailItem = (contentTreeDetail: ContentTreeDetail, parent: string) => {
    const data = { ...contentTreeDetail, id: contentTreeDetail.contentLink, name: contentTreeDetail.name, parent: parent, isBranch: contentTreeDetail.hasChildren } as ItemDetail
    data.children = [];
    return data;
}
export async function loadChildren(element: ItemDetail): Promise<ItemDetail[]> {
    const fetchedData = await getContentTree(element.id);
    if (!fetchedData) {
        return [];
    }
    element.children = element.children || [];
    element.childrenItem = element.childrenItem || []
    return (fetchedData.children || []).map(c => {
        element.children.push(c.contentLink);
        const data = convertResponseToDetailItem(c, element.id);
        element.childrenItem.push(data);
        return data;
    })
}
