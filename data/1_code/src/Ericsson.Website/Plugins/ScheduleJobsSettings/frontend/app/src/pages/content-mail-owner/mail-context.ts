import { createContext } from "react";
import { ContentMailPageData, ContentOwnerMailDds, JobMode } from "../../models/content-owner-mail/content-owner-setting";
const defaultSettings: ContentOwnerMailDds = {
    addMailOwnerConfig: {
        applyForLanguageVersion: true,
        contentTypeIds: [],
        newMail: "",
        rootId: "1",
        disable: false,
        rootName: "Root"
    },
    jobMode: JobMode.Add,
    switchMailOwnerConfig: {
        contentTypeIds: [],
        newMail: "",
        oldMail: "",
        rootId: "1",
        disable: false,
        rootName: "Root",

    }

}


const defaultPageData = {
    contentTypes: [],
    settings: defaultSettings
} as ContentMailPageData;

export const MailContext = createContext<ContentMailPageData>(defaultPageData);