import * as classNames from "classnames";
import * as React from "react";

export interface PaginationProps {
    totalPage: number;
    currentPage: number;
    onPageChange: (page: number) => void;
}

const Pagination = (props: PaginationProps) => {
    const { onPageChange, totalPage, currentPage } = props;
    const start = currentPage > 1 ? currentPage - 1 : currentPage;
    const end = start + 2 > totalPage ? totalPage : start + 2;
    const handlePagerClick = (event: React.MouseEvent<HTMLElement>) => {
        const elem = event.target as HTMLElement;
        const page = elem?.dataset?.page || '0';

        onPageChange(parseInt(page));
    };
    return (
        <>
            <ul className="psp-pagination">
                <li onClick={handlePagerClick}
                    className={classNames('previous', {
                        'disabled': currentPage <= 1,
                    })}
                    data-page={currentPage - 1}>Previous</li>

                {
                    Array.from({ length: end - start + 1 }, (_, i) => i + start).map((value, key) => {
                        return <li onClick={handlePagerClick} key={key} data-page={value} className={`number ${value === currentPage ? 'current' : ''}`}>{value}</li>;
                    })
                }

                <li onClick={handlePagerClick}
                    className={classNames('next', {
                        'disabled': currentPage >= totalPage,
                    })}
                    data-page={currentPage + 1}>Next</li>
            </ul>
        </>
    );
};

export default Pagination;