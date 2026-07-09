import handlebarsTemplate from "@handlebars/paginator.hbs";

interface PaginatorConfigModel {
    outerSelector: string;
    pageItemsSelector: string;
    activeItemSelector: string;
    prevSelector: string;
    nextSelector: string;
    prevHtml: string;
    nextHtml: string;
    counterSelector: string;
    desktopItemCount: number | string;
    mobileItemCount: number | string;
    paginatorSelector: string;
    htmlTemplate?: string;
    uiPath?: string;
    pageCount?: number | string;
}

class Paginator {
    outerSelector: string;
    pageItemsSelector: string;
    activeItemSelector: string;
    prevSelector: string;
    nextSelector: string;
    prevHtml: string;
    nextHtml: string;
    counterSelector: string;
    desktopItemCount: number | string;
    mobileItemCount: number | string;
    shownItems: number;
    paginatorSelector: string;
    htmlTemplate?: string;
    uiPath?: string;
    pageCount?: number | string;
    keepFocus?: boolean;

    constructor({
        outerSelector,
        pageItemsSelector,
        activeItemSelector,
        prevSelector,
        nextSelector,
        prevHtml,
        nextHtml,
        counterSelector,
        desktopItemCount,
        mobileItemCount,
        paginatorSelector,
        htmlTemplate,
        uiPath,
        pageCount
    }: PaginatorConfigModel) {
        this.outerSelector = outerSelector;
        this.pageItemsSelector = pageItemsSelector;
        this.activeItemSelector = activeItemSelector;
        this.prevSelector = prevSelector;
        this.nextSelector = nextSelector;
        this.prevHtml = prevHtml;
        this.nextHtml = nextHtml;
        this.counterSelector = counterSelector;
        this.desktopItemCount = desktopItemCount;
        this.mobileItemCount= mobileItemCount;
        this.paginatorSelector = paginatorSelector;
        this.htmlTemplate = htmlTemplate;
        this.uiPath = uiPath;
        this.pageCount = pageCount;
        this.shownItems = (window.innerWidth < 480) ? parseInt(`${this.mobileItemCount}`) : parseInt(`${this.desktopItemCount}`);

        window.addEventListener('resize', () => {
            this.shownItems = (window.innerWidth < 480) ? parseInt(`${this.mobileItemCount}`) : parseInt(`${this.desktopItemCount}`);
        }, false);
    }

    /**
     * This method is responsible for the initial rendering of the pagination component.
     * 
     * It performs the following operations:
     * 
     * 1. It sets the `pageCount` property to the provided `count` value.
     * 
     * 2. It generates a range of pages based on the provided `index` and `count` values.
     * 
     * 3. It generates the HTML for the pagination component using a Handlebars template and the generated range of pages.
     * 
     * 4. It selects all the elements that match the `paginatorSelector` and sets their inner HTML to the generated HTML.
     * 
     * 5. It registers event listeners for the pagination component using the provided `index`, `pageCount`, and `changeCallback` values.
     * 
     * This method should be called when the pagination component needs to be initially rendered.
     * 
     * @param {number | string} index - The current page index.
     * @param {number | string} count - The total number of pages.
     * @param {Function} changeCallback - The callback function to be called when the page changes.
     */
    initialRenderPages(index: number | string, count: number | string, changeCallback: Function) {
        this.pageCount = count;
        const pages = this.getRange(parseInt(`${index}`), parseInt(`${count}`));
        const html = handlebarsTemplate({ pages: pages });

        document.querySelectorAll(this.paginatorSelector).forEach((element) => {
            element.innerHTML = html;
        });

        this.registerListeners(parseInt(`${index}`), parseInt(`${this.pageCount}`), changeCallback);
        this.removeOldPagination();
    }

    removeOldPagination() {
        document.querySelectorAll('nav.paginator .pagination-group.hidden').forEach((element) => {
            element.remove();
        })
    }

    /**
     * This method is responsible for rendering the pagination component.
     * 
     * It performs the following operations:
     * 
     * 1. It sets the `pageCount` property to the provided `count` value.
     * 
     * 2. It generates a range of pages based on the provided `index` and `count` values.
     * 
     * 3. It generates the HTML for the pagination component using a Handlebars template and the generated range of pages.
     * 
     * 4. It selects all the elements that match the `paginatorSelector` and sets their inner HTML to the generated HTML.
     * 
     * 5. It calls the `showCounter` method to display the current page and total number of pages.
     * 
     * 6. It registers event listeners for the pagination component using the provided `index`, `pageCount`, and `changeCallback` values.
     * 
     * This method should be called when the pagination component needs to be rendered.
     * 
     * @param {number | string} index - The current page index.
     * @param {number | string} count - The total number of pages.
     * @param {number | string} total - The total number of items.
     * @param {Function} changeCallback - The callback function to be called when the page changes.
     */
    renderPages(index: number | string, count: number | string, total: number | string, changeCallback?: Function) {
        this.pageCount = count;
        const pages = this.getRange(parseInt(`${index}`), parseInt(`${count}`));
        const html = handlebarsTemplate({ pages: pages });

        document.querySelectorAll(this.paginatorSelector).forEach((element) => {
            element.innerHTML = html;
        });

        this.showCounter(index, total);
        this.registerListeners(parseInt(`${index}`), parseInt(`${this.pageCount}`), changeCallback);
        this.removeOldPagination();
    }

    
    /**
     * This method is responsible for generating a range of pages for the pagination component.
     * 
     * It performs the following operations:
     * 
     * 1. It calculates the left and right boundaries for the range based on the current page and a delta value.
     * 
     * 2. It iterates over all the pages and adds the pages that fall within the calculated boundaries to the range.
     * 
     * 3. It iterates over the generated range and adds dots ('...') to the range where necessary to indicate skipped pages.
     * 
     * This method should be called whenever the range of pages for the pagination component needs to be generated.
     * 
     * @param {number} c - The current page index.
     * @param {number} m - The total number of pages.
     * @returns {Array<{text?: string | number, value?: string | null | number}>} - The generated range of pages.
     */
    getRange(c: number, m: number) {
        var current = c,
            last = m ,
            delta = 2,
            left = current - delta,
            right = current + delta + 1,
            range: number[] = [],
            rangeWithDots: {text?: string | number, value?: string | null | number}[] = [],
            l,
            offset = this.shownItems - 5

        for (let i = 1; i <= last; i++) {
            if (
              i === 1 // This is the first item
              || Math.abs(i - current) <= (offset / 2) // This is an item within offset
              || ((current - (offset / 2) <= 3) // Current is close to the start...
                && (i <= offset + 3)) // ... and this is an item close to the start
              || ((current + (offset / 2) > last - 3) // Current is close to the end...
                && (i > last - (offset + 3))) // ... and this is an item close to the end
              || i === last // This is the first item
              || last <= this.shownItems // The amount of items is less than amount to show
            ) {
              range.push(i);
              }
        }

        for (let index = 0; index < range.length; ++index) {
            let i = range[index];
            if (l && window.innerWidth < 480) {
                if (i - l === 2) {
                    rangeWithDots.push({ text: l + 1, value: l + 1 });
                } else if (i - l > 2 && l < current) {
                    rangeWithDots.push({ text: '...', value: null });
                } else if (i - l > 2 && l >= current) {
                    rangeWithDots.push({ text: '...', value: null });
                }

            } else if (l && window.innerWidth >= 480) {
                if (i - l === 2) {
                    rangeWithDots.push({ text: l + 1, value: l + 1 });
                } else if (i - l > 2 && l < current) {
                    rangeWithDots.push({ text: '...', value: null });
                } else if (i - l > 2 && l > current) {
                  rangeWithDots.push({ text: '...', value: null });
                }
            }
            rangeWithDots.push({ text: i, value: i });
            l = i;
        }

        return rangeWithDots.length > 1 ? rangeWithDots : [];
    }

    /**
     * This method is responsible for generating a range of pages for the pagination component.
     * 
     * It performs the following operations:
     * 
     * 1. It calculates the left and right boundaries for the range based on the current page and a delta value.
     * 
     * 2. It iterates over all the pages and adds the pages that fall within the calculated boundaries to the range.
     * 
     * 3. It iterates over the generated range and adds dots ('...') to the range where necessary to indicate skipped pages.
     * 
     * This method should be called whenever the range of pages for the pagination component needs to be generated.
     * 
     * @param {number} c - The current page index.
     * @param {number} m - The total number of pages.
     * @returns {Array<{text?: string | number, value?: string | null | number}>} - The generated range of pages.
     */
    gotoPage(pageNum, pageChange) {
        if (pageChange !== undefined)
            pageChange(pageNum);
    }

    /**
     * This method is responsible for showing the 'previous' button in the pagination component.
     * 
     * It selects the outer element of the pagination component and checks if the 'previous' button exists. If it doesn't exist, it inserts the 'previous' button at the beginning of the outer element.
     * 
     * This method should be called whenever the 'previous' button needs to be shown.
     */
    showPrev() {
        const element = document.querySelector(this.outerSelector);

        if(element && !element.querySelector(this.prevSelector)) {
            element.insertAdjacentHTML('afterbegin', this.prevHtml);
        }
    }

    /**
     * This method is responsible for showing the 'next' button in the pagination component.
     * 
     * It selects the outer element of the pagination component and checks if the 'next' button exists. If it doesn't exist, it inserts the 'next' button at the end of the outer element.
     * 
     * This method should be called whenever the 'next' button needs to be shown.
     */
    showNext() {
        const element = document.querySelector(this.outerSelector);

        if(element && !element.querySelector(this.nextSelector)) {
            element.insertAdjacentHTML('beforeend', this.nextHtml);
        }
    }

    /**
     * This method is responsible for registering event listeners for the pagination component.
     * 
     * It performs the following operations:
     * 
     * 1. It selects all the page items and adds 'click' and 'keydown' event listeners to them.
     * 
     * 2. It checks if the total number of pages is greater than 1 and if so, it shows the 'previous' and 'next' buttons.
     * 
     * 3. It checks if the current page is the first or last page and if so, it disables the 'previous' or 'next' button respectively.
     * 
     * 4. It adds 'click' and 'keydown' event listeners to the 'previous' and 'next' buttons.
     * 
     * This method should be called whenever the event listeners for the pagination component need to be registered.
     * 
     * @param {number} cIndex - The current page index.
     * @param {number} pageCount - The total number of pages.
     * @param {Function} pageChange - The callback function to be called when the page changes.
     */
    registerListeners(cIndex: number, pageCount: number, pageChange?: Function) {
        cIndex = cIndex;
        pageCount = pageCount;
        
        document.querySelectorAll<HTMLElement>(this.pageItemsSelector).forEach((element) => {
            const pageNum = element.dataset.pagenum ? parseInt(element.dataset.pagenum) : "";
            
            if(pageNum === cIndex) {
                element.classList.add('active');
                element.setAttribute('aria-current', 'page');
                element.setAttribute('aria-label', 'Page ' + pageNum);
                this.keepFocus && element.focus();
            } else if (!pageNum) {
                element.classList.add('three-dots');
                element.setAttribute('aria-hidden', 'true');
                element.removeAttribute('tabindex');
            } else {
                element.classList.remove('active');
                element.setAttribute('aria-label', 'Page ' + pageNum);
            }

            element.addEventListener('click', (e: Event) => {
                if (element.classList.contains('active') || !element.dataset.pagenum) {
                    return;
                }
        
                e.preventDefault();

                const pageNum = element.dataset.pagenum;
                this.keepFocus = false;
                this.gotoPage(pageNum, pageChange);
            });

            element.addEventListener('keydown', (e: KeyboardEvent) => {
                if (element.classList.contains('active') || !element.dataset.pagenum || e.keyCode !== 13) {
                    return;
                }

                e.preventDefault();
                const pageNum = element.dataset.pagenum;
                this.keepFocus = true;
                this.gotoPage(pageNum, pageChange);
            });
        });

        if (pageCount > 1) {
            this.showPrev();
            this.showNext();
        }

        if (cIndex === 1) {
            document.querySelectorAll(this.prevSelector).forEach((element) => {
                element.classList.add('disabled');
                element.removeAttribute('tabindex');
            });
        } else if (cIndex === pageCount) {
            document.querySelectorAll(this.nextSelector).forEach((element) => {
                element.classList.add('disabled');
                element.removeAttribute('tabindex');
            });
        }

        document.querySelectorAll<HTMLInputElement>(this.prevSelector).forEach((element) => {
            element.addEventListener('click', (e: Event) => {
                if (element.classList.contains('disabled')) {
                    return;
                }

                e.preventDefault();
                const activeItem = document.querySelector<HTMLElement>(this.activeItemSelector);
                const pageNum = activeItem?.dataset.pagenum ? parseInt(activeItem.dataset.pagenum) : 1;
                const gotoPageNumber = pageNum - 1;

                this.keepFocus = false;
                this.gotoPage(gotoPageNumber, pageChange);
            });

            element.addEventListener('keydown', (e: KeyboardEvent) => {
                if (element.classList.contains('disabled') || e.keyCode !== 13) {
                    return;
                }

                e.preventDefault();
                const activeItem = document.querySelector<HTMLElement>(this.activeItemSelector);
                const pageNum = activeItem?.dataset.pagenum ? parseInt(activeItem.dataset.pagenum) : 1;
                const gotoPageNumber = pageNum - 1;
                
                this.keepFocus = true;
                this.gotoPage(gotoPageNumber, pageChange);
            });
        });

        document.querySelectorAll<HTMLInputElement>(this.nextSelector).forEach((element) => {
            element.addEventListener('click', (e: Event) => {
                if (element.classList.contains('disabled')) {
                    return;
                }

                e.preventDefault();
                const activeItem = document.querySelector<HTMLElement>(this.activeItemSelector);
                const pageNum = activeItem?.dataset.pagenum ? parseInt(activeItem.dataset.pagenum) : 1;
                const gotoPageNumber = pageNum + 1;

                this.keepFocus = false;
                this.gotoPage(gotoPageNumber, pageChange);
            });

            element.addEventListener('keydown', (e: KeyboardEvent) => {
                if (element.classList.contains('disabled') || e.keyCode !== 13) {
                    return;
                }

                e.preventDefault();
                const activeItem = document.querySelector<HTMLElement>(this.activeItemSelector);
                const pageNum = activeItem?.dataset.pagenum ? parseInt(activeItem.dataset.pagenum) : 1;
                const gotoPageNumber = pageNum + 1;

                this.keepFocus = true;
                this.gotoPage(gotoPageNumber, pageChange);
            });
        });
    }

    /**
     * This method is responsible for showing the counter in the pagination component.
     * 
     * It calculates the label for the counter based on the current page, total number of items, and page size, and sets the inner HTML of the counter element to the calculated label.
     * 
     * This method should be called whenever the counter needs to be shown.
     * 
     * @param {number} pageNum - The current page number.
     * @param {number} total - The total number of items.
     */
    showCounter(pageNum, total) {
        const pageSize = parseInt(document.querySelector(this.counterSelector)?.getAttribute('size') || "");
        let label = "";

        if (pageSize > 0 && total > 0) {
            if (pageNum == 1) {
                if (total < pageSize) {
                    label = pageNum + " - " + total + " of " + total;
                } else {
                    label = pageNum + " - " + pageSize + " of " + total;
                }

            } else {
                const minVal = ((pageNum - 1) * pageSize) + 1;
                let maxVal = pageNum * pageSize;

                if (maxVal > total)
                    maxVal = total;

                label = minVal + " - " + maxVal + " of " + total;
            }
        }

        document.querySelectorAll(this.counterSelector).forEach((element) => {
            element.innerHTML = label;
        });
    }
}

const paginator = new Paginator({
    outerSelector: '.pagination-group-js .pagination',
    pageItemsSelector: '.pagination-group-js .pagination .page',
    activeItemSelector: '.pagination-group-js .pagination>li.active',
    prevSelector: '.pagination-group-js .pagination>li.arrow-left',
    nextSelector: '.pagination-group-js .pagination>li.arrow-right',
    prevHtml: '<li data-value="left" class="arrow-left" tabindex="0" aria-label="Previous page"><i class="icon icon-arrow-left"></i></li>',
    nextHtml: '<li data-value="right" class="arrow-right" tabindex="0" aria-label="Next page"><i class="icon icon-arrow-right"></i></li>',
    counterSelector: '#paginationCounter',
    desktopItemCount: 7,
    mobileItemCount: 5,
    paginatorSelector: 'nav.paginator .pagination-group-js',
    htmlTemplate: '<ul class="pagination">{{#each pages}}<li class="page" data-pagenum="{{this.value}}" tabindex="0">{{this.text}}</li>{{/ each}}</ul>',
    uiPath: window["uibasepath"],
    pageCount: 0
});

export default Paginator;
export { paginator };
