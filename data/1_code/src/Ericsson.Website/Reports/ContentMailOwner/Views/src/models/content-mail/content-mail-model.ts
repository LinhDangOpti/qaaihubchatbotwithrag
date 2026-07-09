import { ReportPagingModel, TableRowDataBase } from "../../components/common/Table";

export type MailOwnerReportDetail = TableRowDataBase & {
    pageName: string;
    editUrl: string;
    lastChanged: string;
    mailOwner: string;
    language: string;
    pagesVersion: MailOwnerReportDetail[];
}

export type MailOwnerReportResponse = ReportPagingModel<MailOwnerReportDetail>;


export enum SortColumn {
    PageName = 'PageName',
    Saved = 'Saved'
}

