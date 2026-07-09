import { JobMode } from "../../models/content-owner-mail/content-owner-setting";

export const getFieldName = (jobMode: JobMode, name: string) => {
    let prefix = getPropertyByJobMode(jobMode);
    return `${prefix}.${name}`;
}

export const getPropertyByJobMode = (mode: JobMode) => {
    return mode ? "addMailOwnerConfig" : "switchMailOwnerConfig";
}