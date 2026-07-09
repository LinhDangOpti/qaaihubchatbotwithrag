export interface ContentOwnerMailDds {
    jobMode: JobMode;
    addMailOwnerConfig: AddMailOwner;
    switchMailOwnerConfig: SwitchMailOwner;
}
export type ContenMailOwnerPageData = {
    settings: ContentOwnerMailDds,
}
export enum JobMode {
    Switch,
    Add
}

export interface AddMailOwner extends BaseMailOwnerMapping {

}

export interface SwitchMailOwner extends BaseMailOwnerMapping {
    oldMail: string;
}
export type TypeInfo = {
    name: string;
    id: number;
}
export type LanguageInfo = {
    name: string;
    id: string;
}
export type ContentInfo = {
    name: string;
    id: string;
}
export interface BaseMailOwnerMapping {
    newMail: string;
    rootId: string;
    contentTypeIds?: number[];
    rootName: string;
    ignoreRootNode?: boolean;
    includeSubItems?: boolean;
    disable?: boolean;
    applyForLanguageVersion?: boolean;
    applyForMasterVersion?: boolean;
}
export type ContentMailPageData = {
    settings: ContentOwnerMailDds;
    config: PageMailConfig;
}

export type PageMailConfig = {
    contentTypes: TypeInfo[];
}