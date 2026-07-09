import * as React from 'react';
import Box from '@mui/material/Box';
import Table from '@mui/material/Table';
import TableBody from '@mui/material/TableBody';
import TableCell from '@mui/material/TableCell';
import TableContainer from '@mui/material/TableContainer';
import TableHead from '@mui/material/TableHead';
import TablePagination from '@mui/material/TablePagination';
import TableRow from '@mui/material/TableRow';
import TableSortLabel from '@mui/material/TableSortLabel';
import Paper from '@mui/material/Paper';
import Checkbox from '@mui/material/Checkbox';
import { visuallyHidden } from '@mui/utils';

export enum SortDirection {
    Asc,
    Desc
}
export type ReportPagingModel<T extends TableRowDataBase> = {
    total: number;
    pageSize: number;
    pageNumber: number;
    items: T[]
}
export type TableRowDataBase = {
    id: string;
    isSelected: boolean;
}
export interface HeadCell {
    disablePadding: boolean;
    sorKey?: string;
    id: number | string;
    label: string;
    view?: JSX.Element;
    numeric: boolean;
    colSpan?: number;
    rowSpan?: number;
    classes?: string;
}
interface ReportTableProps {
    numSelected: number;
    onRequestSort: (event: React.MouseEvent<unknown>, property: string) => void;
    onSelectAllClick: (event: React.ChangeEvent<HTMLInputElement>) => void;
    order: SortDirection;
    orderBy: string;
    rowCount: number;

}

export type TableDataProps<T extends TableRowDataBase> = {
    headCells: HeadCell[];
    tableData: ReportPagingModel<T>;
    // dataFetcher: (SortDirection: SortDirection, orderBy: string, page: number, rowsPerPage: number) => Promise<ReportPagingModel<T>>;
    rowRender: (row: T) => JSX.Element;
    rowsPerPageOptions?: number[],
    checkRowSpan?: number;
    classes?: string;
    filterData?: FilterModel;
    onRequestChangeData: (filterData: FilterModel) => any;
    usingSelectColumn?: boolean;
}
export type FilterModel = {
    sortDirection: SortDirection,
    orderBy: string,
    pageSize: number,
    pageNumber: number
}
export default function ReportTable<T extends TableRowDataBase>(tableProps: TableDataProps<T>) {
    const { headCells, rowRender, tableData,
        usingSelectColumn = false,
        rowsPerPageOptions = [5, 10, 15, 50],
        checkRowSpan, classes = '',
        onRequestChangeData,
        filterData = {
            orderBy: 'id',
            pageNumber: 0,
            pageSize: 10,
            sortDirection: SortDirection.Desc,
        },
    } = tableProps;

    const [selected, setSelected] = React.useState<readonly string[]>([]);
    const onInternalRequestChangeData = (filterData: FilterModel) => {
        onRequestChangeData(filterData)
    }

    const handleRequestSort = (
        event: React.MouseEvent<unknown>,
        property: string,
    ) => {
        const isAsc = filterData.orderBy === property && filterData.sortDirection === SortDirection.Asc;
        onInternalRequestChangeData({ ...filterData, orderBy: property, sortDirection: isAsc ? SortDirection.Desc : SortDirection.Asc })
    };

    const handleSelectAllClick = (event: React.ChangeEvent<HTMLInputElement>) => {
        if (event.target.checked) {
            const newSelected = tableData.items.map((n) => n.id);
            setSelected(newSelected);
            return;
        }
        setSelected([]);
    };

    const handleClick = (event: React.MouseEvent<unknown>, id: string) => {
        const selectedIndex = selected.indexOf(id);
        let newSelected: readonly string[] = [];

        if (selectedIndex === -1) {
            newSelected = newSelected.concat(selected, id);
        } else if (selectedIndex === 0) {
            newSelected = newSelected.concat(selected.slice(1));
        } else if (selectedIndex === selected.length - 1) {
            newSelected = newSelected.concat(selected.slice(0, -1));
        } else if (selectedIndex > 0) {
            newSelected = newSelected.concat(
                selected.slice(0, selectedIndex),
                selected.slice(selectedIndex + 1),
            );
        }
        setSelected(newSelected);
    };

    const handleChangePage = (event: unknown, newPage: number) => {
        onInternalRequestChangeData({ ...filterData, pageNumber: newPage })
    };

    const handleChangeRowsPerPage = (event: React.ChangeEvent<HTMLInputElement>) => {
        onInternalRequestChangeData({ ...filterData, pageSize: parseInt(event.target.value, 10), pageNumber: 0 })
    };

    const isSelected = (id: string) => selected.indexOf(id) !== -1;

    const TableHeadWithSort = (props: ReportTableProps) => {
        const { onSelectAllClick, numSelected, rowCount, onRequestSort } =
            props;
        const createSortHandler =
            (property: string) => (event: React.MouseEvent<unknown>) => {
                onRequestSort(event, property);
            };
        const convertSortDirection = (order: SortDirection) => {
            if (order == SortDirection.Asc) {
                return 'asc';
            }
            return 'desc';
        }
        return (
            <TableHead>
                <TableRow>
                    {usingSelectColumn && <TableCell padding="checkbox">
                        <Checkbox
                            color="primary"
                            indeterminate={numSelected > 0 && numSelected < rowCount}
                            checked={rowCount > 0 && numSelected === rowCount}
                            onChange={onSelectAllClick}
                            inputProps={{
                                'aria-label': 'select all desserts',
                            }}
                        />
                    </TableCell>}
                    {headCells.map((headCell, index) => (
                        <TableCell
                            className={headCell.classes ?? ''}
                            key={index}
                            colSpan={headCell.colSpan}
                            rowSpan={headCell.rowSpan}
                            align={headCell.numeric ? 'right' : 'left'}
                            padding={headCell.disablePadding ? 'none' : 'normal'}
                            sortDirection={filterData.orderBy === headCell.sorKey ? convertSortDirection(filterData.sortDirection) : false}
                        >
                            {headCell.sorKey
                                ? <TableSortLabel
                                    active={filterData.orderBy === headCell.sorKey}
                                    direction={filterData.orderBy === headCell.sorKey ? convertSortDirection(filterData.sortDirection) : 'asc'}
                                    onClick={createSortHandler(headCell.sorKey)}
                                >
                                    {headCell.view ?? headCell.label}
                                    {filterData.orderBy === headCell.sorKey ? (
                                        <Box component="span" sx={visuallyHidden}>
                                            {filterData.sortDirection === SortDirection.Desc ? 'sorted descending' : 'sorted ascending'}
                                        </Box>
                                    ) : null}
                                </TableSortLabel>
                                : (headCell.view ?? headCell.label)
                            }
                        </TableCell>

                    ))}
                </TableRow>
            </TableHead>
        );
    }
    if (!tableData?.items?.length) {
        return <div>-----------------loading report------------------</div>
    }
    return (
        <Box sx={{ width: '100%' }}>
            <Paper sx={{ width: '100%', mb: 2 }}>
                <TableContainer>
                    <Table
                        className={classes}
                        sx={{ minWidth: 750 }}
                        aria-labelledby="tableTitle"
                    >
                        <TableHeadWithSort
                            numSelected={selected.length}
                            order={filterData.sortDirection}
                            orderBy={filterData.orderBy}
                            onSelectAllClick={handleSelectAllClick}
                            onRequestSort={handleRequestSort}
                            rowCount={tableData.items.length}
                        />
                        <TableBody>
                            {tableData.items.map((row, index) => {
                                const isItemSelected = isSelected(row.id);
                                const labelId = `enhanced-table-checkbox-${index}`;

                                return (
                                    <TableRow
                                        hover
                                        onClick={(event: any) => handleClick(event, row.id)}
                                        role="checkbox"
                                        aria-checked={isItemSelected}
                                        tabIndex={-1}
                                        key={index}
                                        selected={isItemSelected}
                                        sx={{ cursor: 'pointer' }}
                                    >
                                        {usingSelectColumn && <TableCell padding="checkbox" rowSpan={checkRowSpan}>
                                            <Checkbox
                                                color="primary"
                                                checked={isItemSelected}
                                                inputProps={{
                                                    'aria-labelledby': labelId,
                                                }} />
                                        </TableCell>}
                                        {rowRender(row)}
                                    </TableRow>
                                );
                            })}
                        </TableBody>
                    </Table>
                </TableContainer>
                <TablePagination
                    rowsPerPageOptions={rowsPerPageOptions}
                    component="div"
                    count={tableData.total}
                    rowsPerPage={filterData.pageSize}
                    page={filterData.pageNumber}
                    onPageChange={handleChangePage}
                    onRowsPerPageChange={handleChangeRowsPerPage}
                />
            </Paper>
        </Box>
    );
}