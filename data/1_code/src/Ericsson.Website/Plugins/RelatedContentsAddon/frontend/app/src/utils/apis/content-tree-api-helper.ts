import { ItemDetail } from '../../components/common';
import {
    ContentTreeDetail,
    ContentTreeDetailResponse,
} from '../../models/common';

export class ContentTreeApiHelper {
    static convertResponseToDetailItem = (contentTreeDetail: ContentTreeDetail, parent: string) => {
        const data = { ...contentTreeDetail, id: contentTreeDetail.contentLink, name: contentTreeDetail.name, parent: parent, isBranch: contentTreeDetail.hasChildren } as ItemDetail
        data.children = [];
        return data;
    }
    static async loadChildren(id: string): Promise<ItemDetail[]> {
        const fetchedData = await ContentTreeApiHelper.getContentTree(id);
        if (!fetchedData) {
            return [];
        }
        return (fetchedData.children || []).map(c => {
            const data = ContentTreeApiHelper.convertResponseToDetailItem(c, id);
            return data;
        })
    }

    static async getContentTree(contentId: string, selectNode?: string, customHeader: Record<string, string> = {}): Promise<ContentTreeDetailResponse | undefined> {
        try {
            const antiForekeyToken = ContentTreeApiHelper.getVerificationToken();
            let url = `/EPiServer/CMS/ContentTree/GetContentTreeNodes/${contentId}`;
            if (selectNode) {
                url += `?selected=${selectNode}`;
            }
            const response = await fetch(url,
                {
                    headers: {
                        'requestverificationtoken': antiForekeyToken,
                    },
                });
            if (response.ok) {
                return await response.json() as ContentTreeDetailResponse;
            }
        } catch (error) {
            console.error(error);

        }
        return undefined;
    }

    static getVerificationToken() {
        const requestVerificationToken = document.querySelector<HTMLInputElement>('input[name="__RequestVerificationToken"]')?.value;
        return requestVerificationToken;
    }
}
