export type ApiResponse<T> = {
    errorMessage: string | null;
    errorDetails: ErrorDetail[] | null;
    data: T | null;
    isSuccess: boolean;
}

export interface ErrorDetail {
    id: string;
    message: string;
}
export type PageConfig = {
    basePagePath: string;
    getApi: string;
    postApi: string;
    pageName: string;
}

export type ContentTreeDetailResponse = ContentTreeDetail & {
    children: ContentTreeDetail[] | null;
}
export type ContentTreeDetail = {
    contentLink: string;
    isRoot: boolean;
    isStartPage: boolean;
    name: string;
    hasTemplate: boolean;
    hasChildren: boolean;
    base: string;
    selectionPath: ContentTreeDetail[]
}

export type ContentInfo = {
    name: string;
    id: string;
}