interface ResponsiveTableWrapperConfigModel {
    tableSelector: string;
    tableExcludeSelector: string;
}

class ResponsiveTableWrapper {
    tableSelector: string;
    tableExcludeSelector: string;

    constructor({
        tableSelector,
        tableExcludeSelector
    }: ResponsiveTableWrapperConfigModel) {
        this.tableSelector = tableSelector;
        this.tableExcludeSelector = tableExcludeSelector;

        this.init();
    }

    init() {
        const tables = document.querySelectorAll(this.tableSelector);

        tables.forEach((table) => {
            if(table.closest(this.tableExcludeSelector)) {
                return;
            }

            if(!table.parentElement?.classList.contains('table-wrapper')) {
                const wrapEl = document.createElement('div');

                wrapEl.classList.add('table-wrapper');

                table.after(wrapEl);
                wrapEl.append(table);

                if(!table.classList.contains('eds-table')) {
                    table.classList.add('eds-table');
                }
            }
        });
    }
}

const responsiveTableWrapper = new ResponsiveTableWrapper({
    tableSelector: '#primarycontent table:not(.chart-tooltip table)',
    tableExcludeSelector: '.ericsson-cookie-info'
});

export default ResponsiveTableWrapper;
export { responsiveTableWrapper };
