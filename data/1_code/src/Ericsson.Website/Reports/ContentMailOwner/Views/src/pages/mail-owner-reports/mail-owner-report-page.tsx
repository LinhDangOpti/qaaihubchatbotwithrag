/* eslint-disable comma-dangle */
import { Box, Grid, SxProps, TableCell, Theme } from "@mui/material";
import ReportTable, { FilterModel, HeadCell, ReportPagingModel, SortDirection } from "../../components/common/Table"
import { MailOwnerReportDetail, SortColumn } from "../../models/content-mail/content-mail-model";
import { RootSelectComponent } from "./root-select-component";
import { Button, Label } from "reactstrap";
import { useState } from "react";
import LoadingIcon from "../../components/common/Spinner";
import NotificationBar from "../../components/common/notifications/notification-bar";
import "./style.css";
import { DateRangePicker } from 'rsuite';
import { addDays, addMilliseconds, addYears, isBefore } from "date-fns";
import { RangeType } from "rsuite/esm/DatePicker";
import { DateRange } from "rsuite/esm/DateRangePicker";

const pageStyles: SxProps<Theme> = {

}
const headCells: HeadCell[] = [{
    id: 10,
    label: "Page Name",
    sorKey: SortColumn.PageName,
    disablePadding: false,
    numeric: false,

},
{
    id: 20,
    label: "Content Mail Owner",
    disablePadding: false,
    numeric: false,
},
{
    id: 30,
    label: "Last Changed",
    sorKey: SortColumn.Saved,
    disablePadding: false,
    numeric: false,
},
{
    id: 40,
    label: "Version Name",
    disablePadding: false,
    colSpan: 1,
    numeric: false,
},
{
    id: 50,
    label: "Version Mail Owner",
    disablePadding: false,
    numeric: false,
},
{
    id: 60,
    label: "Version Last Changed",
    disablePadding: false,
    numeric: false,
},
];
const defaultFilterData: FilterModel = {
    orderBy: SortColumn.Saved,
    pageNumber: 0,
    pageSize: 10,
    sortDirection: SortDirection.Desc
}
export const MailOwnerReportPage = () => {
    const today = new Date(`${new Date().toDateString()} 00:00:00`);
    const minYear = addYears(today, -1);

    const ranges: RangeType<DateRange>[] =
        [
            {
                label: "Last 30 days",
                value: [addDays(today, -30), addMilliseconds(today, -1)],
            },
            {
                label: "Last 7 days",
                value: [addDays(today, -7), addMilliseconds(today, -1)],


            },
            {
                label: "Yesterday",
                value: [addDays(today, -1), addMilliseconds(today, -1)],


            },
            {
                label: "Today",
                value: [today, addMilliseconds(addDays(today, 1), -1)],


            }
        ] as RangeType<DateRange>[];

    const [loading, setLoading] = useState(false);
    const [root, setRoot] = useState('5');
    const [startDate, setStartDate] = useState<Date>(null);
    const [stopDate, setStopDate] = useState<Date>(null);
    const [filter, setFilter] = useState(defaultFilterData);
    const [tableData, setTableData] = useState<ReportPagingModel<MailOwnerReportDetail>>(null);
    const [notificationMessage, setNotificationMessage] = useState<string>();

    const renderPageVersion = (pages: MailOwnerReportDetail[]) => {
        if (pages.length == 0) {
            return <>
                <TableCell />
                <TableCell />
                <TableCell /></>
        }
        return <>

            <TableCell className="page-version-cell page-name">
                {pages.map((pageVersion, index) => {
                    return <div key={index} className="page-version-cell-detail">{renderItemDetailHeading(pageVersion)} </div>
                })}
            </TableCell>

            <TableCell className="page-version-cell mail-owner" >
                {pages.map((pageVersion, index) => {
                    return <div key={index} className="page-version-cell-detail" >{pageVersion.mailOwner}</div>
                })}
            </TableCell>

            <TableCell className="page-version-cell last-changed">
                {pages.map((pageVersion, index) => {
                    return <div key={index} className="page-version-cell-detail" >{pageVersion.lastChanged}</div>
                })}
            </TableCell>

        </>

    }

    function renderItemDetailHeading(pageVersion: MailOwnerReportDetail) {
        if (pageVersion.editUrl) {
            return <a href={pageVersion.editUrl} target="_blank">{pageVersion.pageName} ({pageVersion.language})</a>
        }

        return <span>{pageVersion.pageName} {pageVersion.language ? `(${pageVersion.language})` : ''} </span>
    }

    const rowRender = (row: MailOwnerReportDetail) => {
        return <>
            <TableCell id={row.id.toString()}
                className="page-version-cell page-name"
                align="left"
            >
                {renderItemDetailHeading(row)}
            </TableCell>
            <TableCell className="page-version-cell mail-owner" align="left" >{row.mailOwner}</TableCell>
            <TableCell className="page-version-cell last-changed" align="left" >{row.lastChanged}</TableCell>
            {renderPageVersion(row.pagesVersion)}
        </>
    }

    const getFilterQueryParams = (filterData: FilterModel) => {
        const searchParamsRecord: Record<string, any> = { ...filterData, pageNumber: filterData.pageNumber + 1, root };
        if (startDate) {
            searchParamsRecord["startDate"] = startDate.toJSON();
        }
        if (stopDate) {
            searchParamsRecord["stopDate"] = stopDate.toJSON();
        }
        const searchParams = new URLSearchParams(searchParamsRecord);
        const result = searchParams.toString();
        console.log(result);
        return result;
    }

    const dataFetcher = async (filterData: FilterModel) => {
        let data: ReportPagingModel<MailOwnerReportDetail> = { items: [], ...filterData, total: 0 };
        setLoading(true);
        try {

            const searchParams = getFilterQueryParams(filterData);
            console.warn(searchParams)
            const dataResponse = await fetch('/api/content-mail-report?' + searchParams);
            if (dataResponse.ok) {
                data = await dataResponse.json() as ReportPagingModel<MailOwnerReportDetail>;
            }
        } catch (error) {
            console.error(error);
        }
        finally {
            setLoading(false)
        }
        setTableData(data);

    }

    const filterReport = async () => {
        await dataFetcher(filter)
    }

    const onRequestChangeData = async (filterData: FilterModel) => {
        setFilter(filterData);
        await dataFetcher(filterData);
    }
    const exportReport = async () => {
        const ids = tableData?.items.map(m => m.id) || [];
        if (!ids.length) {
            setNotificationMessage("No data to export");
            return;
        }
        window.open('/api/content-mail-report/export?ids=' + ids.join(','));
    }

    const exportAllReport = async () => {
        const searchParamsRecord: Record<string, any> = { ...filter, pageNumber: filter.pageNumber + 1, root };
        if (startDate) {
            searchParamsRecord["startDate"] = startDate.toJSON();
        }
        if (stopDate) {
            searchParamsRecord["stopDate"] = stopDate.toJSON();
        }
        const searchParams = getFilterQueryParams(filter);
        window.open('/api/content-mail-report/export-all-data?' + searchParams);
    }

    const onDateTimeSelect = (selectedRanges: Date[]) => {
        setStartDate(selectedRanges?.at(0))
        setStopDate(selectedRanges?.at(1))
    }


    return <>
        {loading && <LoadingIcon />}
        {notificationMessage && <NotificationBar oncClose={() => setNotificationMessage("")} message={notificationMessage} />}
        <Grid container style={{ width: '80%' }} direction={"column"} rowGap={"20px"} sx={pageStyles}>
            <Box>
                <Label className="heading">Search start page</Label>
                <RootSelectComponent onSelectNode={(node) => {
                    setRoot(node.id)
                }} name={"Global"} id={'5'} />
            </Box>

            <Box>
                <Label className="heading">Last changed range</Label>
                <Grid className="config-row" style={{ width: 300 }} container >
                    <div className="config-column" style={{ width: 300, border: '1px solid #b4b4b4', borderRadius: '4px' }}>
                        <DateRangePicker ranges={ranges} disabledDate={(date: Date) => isBefore(date, minYear)}
                            onChange={onDateTimeSelect} appearance="subtle" placeholder="Select Range" style={{ width: 500 }} />
                    </div>
                </Grid>
            </Box>
            <Grid className="report-action config-row" columnGap={10} style={{ width: 300, columnGap: 0 }} container direction={"row"}>
                <Button color="primary" onClick={exportAllReport}>Export</Button>

            </Grid>
            {tableData?.items?.length > 0 && <ReportTable
                classes="mail-owner-report-table"
                filterData={filter}
                tableData={tableData}
                onRequestChangeData={onRequestChangeData}
                headCells={headCells}
                rowRender={rowRender} />}
        </Grid >

    </>
}