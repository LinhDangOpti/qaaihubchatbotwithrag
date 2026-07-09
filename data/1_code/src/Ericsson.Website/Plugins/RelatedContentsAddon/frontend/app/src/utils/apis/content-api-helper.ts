import { ContentDataModel } from '../../models/common';

export class ContentApiHelper {
    static async getContentData(contentId: string) {
        const requestVerificationToken = ContentApiHelper.getVerificationToken();
        const response = await fetch(`/EPiServer/cms/Stores/contentdata/${contentId}`, {
            "headers": {
                "requestverificationtoken": requestVerificationToken,
            },
            "method": "GET",
        }).then(s => s.json());

        return response as ContentDataModel;
    }

    static getVerificationToken() {
        const requestVerificationToken = document.querySelector<HTMLInputElement>('input[name="__RequestVerificationToken"]')?.value;
        return requestVerificationToken;
    }
}
