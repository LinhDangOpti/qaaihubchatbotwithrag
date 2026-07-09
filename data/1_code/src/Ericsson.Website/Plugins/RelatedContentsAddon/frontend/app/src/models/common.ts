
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
export type ExternalContextModel = {
    link: string;
}
export type ContentDataModel = {
    publicUrl: string,
    previewUrl: string,
    permanentLink: string,
    hasTemplate: true,
    name: string,
    contentLink: string,
    parentLink: string,
    uri: string,
    contentGuid: string,
    contentTypeID: number,
    contentTypeName: string,
    assetsFolderLink: string,
    properties: Record<string, any>
    created: string,
    createdBy: string,
    status: number,
    typeIdentifier: string,
}
export enum CacheMode {
    ContentIdMode,
    CacheKeyMode
}

export type RelatedPagingModel = {
    pageData: PagingModel<RelatedInfoModel>;
    seletedIds: string[]
}
export type CachedRelatedDataModel = {
    fetchedData: Record<number, RelatedPagingModel>;
    currentSelectedIds: string[];
    seletedItems: RelatedInfoModel[];
    currentPaingData: PagingModel<RelatedInfoModel>;
    pageNumber: number;
    total: number;
}

export type PagingModel<T> = {
    items: T[],
    pageSize: number,
    pageNumber: number,
    total: number
}
export type RelatedInfoModel = {
    contentLink: string;
    isExternal: boolean;
    siteName: string;
    uri: string;
    language: string;
    name: string;
    updateInfo: UpdateContentInfo;
    treePath: string[];
    isChecked?: boolean;
    isDisabled?: boolean;
    contentTypeId: number;
    contentTypeName: string;
    index: number;
}
export type RelatedInfoUpdateModel = RelatedInfoModel & {
    updateInfo: UpdateContentInfo
}

export type BaseApiData<T> = {
    isSuccess: boolean;
    data: T;
    errorMessage?: string;
}
export type ReplaceLinkTestBaseModel = ReplaceLinkModel & {
    runInScheduleJob?: boolean;

}
export type ReplaceInternalLinkTestModel = ReplaceLinkTestBaseModel;
export type ReplaceLinkModel = {
    forceUpdate?: boolean,
    from: string;
    to: string;
    contentIds: string[];
    ignoreValidationErrorIds?: string[];
    isTest?: boolean;
}
export enum ReplacementMode {
    StartsWith = '0',
    FullMatch = '1',
    MatchUrlPathOnly = '2'
}
export type ReplaceExternalLinkTestModel = ReplaceExternalLinkModel & ReplaceLinkTestBaseModel;
export type ReplaceExternalLinkModel = ReplaceLinkModel & {
    replacementMode: ReplacementMode
}

export type UpdateResultInfo = {
    contentName: string;
    contentLink: string;
    language: string;
    updatePropInfos: UpdatePropInfo[]
}

export type UpdateReferencesResults = {
    downloadUrl: string;
    runInScheduleJob: boolean;
    nextScheduleJobRun: Date;
    updateInfos: UpdateContentInfo[];
    validationGroups: ValidationErrorGroup[];
    duplicateConfigErrors: DuplicateConfigError[];
    message: string;
    isSuccess: boolean;

}
export type LinkChangesConfigurationModel = {
    relatedContentReferences: ContentReference[];
    createdDate: string;
    id: string;
    changedBy: string;
    ignoreValidationErrorIds: string[];
    forceUpdate: boolean;
    replaceFrom: any;
    replaceTo: any;
};

export type DuplicateConfigError = {
    linkChangesConfiguration: LinkChangesConfigurationModel;
    contentInfos: ContentInfo[];
};

export type ValidationErrorGroup = {
    contentTypeId: number;
    contentTypeName: string;
    errors: ValidationError[];
}
export type ContentReference = {
    id: string;
    workId: string;
}
export interface UpdateContentInfo {
    contentLink: string;
    properties: UpdatePropInfo[];
    customProperties: UpdatePropertyListInfo[];
    validationErrors: ValidationError[];
    message: string;
    status: UpdateStatus;
}

export type ValidationError = {
    typeId: number,
    contentTypeId: number,
    contentTypeName: string,
    id: string,
    source: any,
    validationType: number,
    severity: number,
    propertyName: string,
    errorMessage: string,
    relatedProperties: string[];
    isSkipped?: boolean;
}

export interface UpdatePropertyListInfo extends UpdatePropInfo {
    properties: UpdatePropInfo[];
}

export interface UpdatePropInfo {
    propertyName: string;
    totalChanges: number;
    hasChanges: boolean;
    message: string;
    status: UpdateStatus;
}

export enum UpdateStatus {
    None,
    Success,
    Failure
}

export type PageConfiguration = {
    maxUpdateContents: number;
}


export const appConstants = {
    scheduleJobLink: '/EPiServer/EPiServer.Cms.UI.Admin/default#/ScheduledJobs/detailScheduledJob/fbae5398-b5f6-4c12-a941-937b2c9dbd14',
}


export enum ReplacementLinkType {
    internal = 'internal',
    external = 'external'
}