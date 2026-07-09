import { ApiResponse, ContentTreeDetailResponse, PageConfig } from "../../models/common"

export async function getSettings<T>(pageConfig: PageConfig): Promise<ApiResponse<T>> {
    try {
        const settingsResponse = await fetch(`/${pageConfig.basePagePath}/${pageConfig.getApi}`);
        if (settingsResponse.ok) {
            return (await settingsResponse.json()) as ApiResponse<T>;
        }
        return errorResult("fetch settings get unexpcted errors");
    } catch (error) {
        console.error(error);
        return errorResult(error as any);

    }
}

export async function postData<T>(url: string, data: T): Promise<ApiResponse<T>> {
    try {
        if (!data) {
            return errorResult("data is invalid");
        }
        const settingsResponse = await fetch(`/${url}`, {
            method: "post",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(data)
        });

        if (settingsResponse.ok) {
            return (await settingsResponse.json()) as ApiResponse<T>;
        }
        return errorResult("post data get errors");
    } catch (error) {
        console.error(error);
        return errorResult(error as any);
    }

}

export async function updateSettings<T>(pageConfig: PageConfig, data: T): Promise<ApiResponse<T>> {
    try {
        if (!data) {
            return errorResult("data is invalid");
        }
        const settingsResponse = await fetch(`/${pageConfig.basePagePath}/${pageConfig.postApi}`, {
            method: "post",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(data)
        });

        if (settingsResponse.ok) {
            return (await settingsResponse.json()) as ApiResponse<T>;
        }
        return errorResult("update settings get errors");
    } catch (error) {
        console.error(error);
        return errorResult(error as any);
    }

}

export function errorResult<T>(message: string): ApiResponse<T> {
    return { errorMessage: message, isSuccess: false } as ApiResponse<T>;
}

export async function getContentTree(contentId: string, selectNode?: string, customHeader: Record<string, string> = {}): Promise<ContentTreeDetailResponse | undefined> {
    try {
        const antiForekeyToken = (document.querySelector('input[name="__RequestVerificationToken"]') as any)?.value;
        let url = `/EPiServer/CMS/ContentTree/GetContentTreeNodes/${contentId}`;
        if (selectNode) {
            url += `?selected=${selectNode}`;
        }
        const response = await fetch(url,
            {
                headers: {
                    'requestverificationtoken': antiForekeyToken
                }
            });
        if (response.ok) {
            return await response.json() as ContentTreeDetailResponse;
        }
    } catch (error) {
        console.error(error);

    }
    return undefined;
}