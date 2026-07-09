interface ReferenceTooltipsConfigModel {
    wrapRefLinkSelector: string;
    refLinkSelector: string;
    refPoWrapSelector: string;
    mainSelector: string;
    sectionPageSelector: string;
    refItemSelector: string;
    sectionMenuSelector: string;
}

class ReferenceTooltips {
    wrapRefLinkSelector: string;
    refLinkSelector: string;
    refPoWrapSelector: string;
    mainSelector: string;
    sectionPageSelector: string;
    refItemSelector: string;
    sectionMenuSelector: string;
    wrapRefLink?: NodeListOf<HTMLElement> | null;
    refLink?: NodeListOf<HTMLElement> | null;
    refPoWrap?: NodeListOf<HTMLElement> | null;
    main?: HTMLElement | null;
    sectionPage?: HTMLElement | null;
    refItem?: NodeListOf<HTMLElement> | null;
    sectionMenu?: NodeListOf<HTMLElement> | null;


    constructor({
        wrapRefLinkSelector,
        refLinkSelector,
        refPoWrapSelector,
        mainSelector,
        sectionPageSelector,
        refItemSelector,
        sectionMenuSelector
    }: ReferenceTooltipsConfigModel) {
        this.wrapRefLinkSelector = wrapRefLinkSelector;
        this.refLinkSelector = refLinkSelector;
        this.refPoWrapSelector = refPoWrapSelector;
        this.mainSelector = mainSelector;
        this.sectionPageSelector = sectionPageSelector;
        this.refItemSelector = refItemSelector;
        this.sectionMenuSelector = sectionMenuSelector;

        this.wrapRefLink = document.querySelectorAll<HTMLElement>(this.wrapRefLinkSelector);
        this.refLink = document.querySelectorAll<HTMLElement>(this.refLinkSelector);
        this.refPoWrap = document.querySelectorAll<HTMLElement>(this.refPoWrapSelector);
        this.main = document.querySelector<HTMLElement>(this.mainSelector);
        this.sectionPage = document.querySelector<HTMLElement>(this.sectionPageSelector);
        this.refItem = document.querySelectorAll<HTMLElement>(this.refItemSelector);
        this.sectionMenu = document.querySelectorAll<HTMLElement>(this.sectionMenuSelector);


        this.init();
    }

    init() {
        this.wrapReferenceLink();
        this.showReferenceOnClick();
        this.addEvents();
    }

    setLabel(item: HTMLElement){
        const ref = item,
            refNum = Number(ref.textContent?.replace('[','').replace(']','')),
            refItem = document.querySelector<HTMLElement>('.list-se-refs .item-se-row .item-se-ref:nth-child(' + refNum + ') .item-se-ref__tle'),
            refContent = refItem?.querySelector('a') ? refItem?.querySelector('a')?.textContent?.trim() : refItem?.textContent?.trim();

        if (refItem) {
            item.setAttribute('aria-label', refNum + ': ' + refContent);
        }
    }

    openTooltip(item: HTMLElement) {
        const isETR = this.main ? true : false;
        const isSSP = this.sectionPage ? true : false;

        const wST = window.scrollY;
        const wW = window.innerWidth;
        const refLink = this.refLink;
        const topHeight = this.sectionMenu ? 106 : 64;
        const poWrap = this.refPoWrap;
        const ref = item;
        const refWidth = ref.clientWidth;
        const refNum = Number(ref.textContent?.replace('[','').replace(']',''));
        const refItem = document.querySelectorAll<HTMLElement>('.list-se-refs .item-se-row .item-se-ref:nth-child(' + refNum + ')');
        const refItemLength = this.refItem?.length || 0;

        if (refItem.length && !isNaN(refNum) && refNum <= refItemLength) {
            const refItemHtml = refItem.item(0).outerHTML;
            const refItemWidth = refItem.item(0).offsetWidth;
            const refItemHeight = refItem.item(0).offsetHeight;
            const refItemPosTop = ref.getBoundingClientRect().top + window.scrollY;
            const refItemPosMobile = refItemPosTop - wST - topHeight < refItemHeight * refItemWidth / 212 ? ' po-pull-down' : '';

            let refItemPosLeft: number | string = 0;
            let poWrapClass = "";
            let refItemPosDesktop = "";

            if(ref.getBoundingClientRect().left + window.scrollX + refWidth / 2 + 106 > wW) {
                refItemPosLeft = wW - 216 + 'px';
            } else if(ref.getBoundingClientRect().left + window.scrollX - 110 < 0) {
                refItemPosLeft = '8px';
            } else {
                refItemPosLeft = ref.getBoundingClientRect().left + window.scrollX - 100 + ref.clientWidth / 2 + 'px';
            }

            refLink?.item(0).classList.remove('active');
            poWrap?.forEach((ref) => ref.remove());
            ref.classList.add('active');

            if(isETR){
                poWrapClass = " ref-po-wrap--etr";

                if(item.closest('.etr-block-right') || item.closest('.etr-block-full')){
                    poWrapClass += " po-pull-right";
                }
            }
            else if(isSSP){
                if (document.querySelectorAll('.row__leftmenu-wrap').length && item.closest('.container-ssp-main'))
                    poWrapClass = " ref-po-wrap--ssp-lm";
                else if(!document.querySelectorAll('.row__leftmenu-wrap').length && item.closest('.container-ssp-main'))
                    poWrapClass = " ref-po-wrap--ssp-sc";
                else if(item.closest('.block')){
                    poWrapClass = " ref-po-wrap--ssp-bl";

                    const block = item.closest('.block');

                    if(window.innerWidth - (block?.clientWidth || 0) - (block?.getBoundingClientRect().left || 0 + window.scrollX) > 256){
                        refItemPosLeft = (block?.clientWidth || 0) + (block?.getBoundingClientRect().left || 0) + window.scrollX + 32 + 'px';
                    }else{
                        refItemPosDesktop = " po-block-lg po-pull-down--lg"
                    }
                }
            }

            item.setAttribute('aria-expanded', 'true');
            document.body.insertAdjacentHTML('beforeend', '<div class="ref-po-wrap' + poWrapClass + refItemPosMobile + refItemPosDesktop + '" style="top: ' + refItemPosTop + 'px;left:' + refItemPosLeft + ';">' + refItemHtml + '</div>');

            document.addEventListener('focusin', this.handleFocusOnTooltip.bind(this));
        }
    }

    showReferenceOnClick() {
        // re-check selector
        this.refLink = document.querySelectorAll<HTMLElement>(this.refLinkSelector);
        this.refPoWrap = document.querySelectorAll<HTMLElement>(this.refPoWrapSelector);

        this.refLink?.forEach((item) => {
            this.setLabel(item);
            item.addEventListener('click', (e) => {
                e.preventDefault();

                this.openTooltip(item);
            });

            item.addEventListener('keydown', (e) => {
                if(e.key === 'Enter') {
                    const isActive = item.classList.contains('active');

                    this.removeElement();

                    if(!isActive) {
                        this.openTooltip(item);
                    }
                }
            });
        });
    }

    wrapReferenceLink() {
        const isETR = this.main ? true : false;
        const isSSP = this.sectionPage ? true : false;

        if(isSSP || isETR){
            const contentInPage = this.wrapRefLink;
            const refItemLength = this.refItem?.length;
            let renderedRefItem = this.refLink;

            renderedRefItem?.forEach((item) => {
                item.childNodes && item.childNodes.length &&item.after(...Array.from(item.childNodes));

                item.remove();
            });

            contentInPage?.forEach((el) => {
                const content = el.innerHTML;
                const regexReference = /\[[0-9]+\]/ig;

                if(
                    content.match(regexReference) 
                    && !el.closest('.clickable')
                    && !el.closest('.eb-box')
                    && !el.closest('.headingblock')
                    && !el.closest('.dividerblock')
                    && !el.closest('.carousel-item')
                ){

                    el.innerHTML = content?.replaceAll(regexReference, (i) => {
                        const refNum = Number(i.replace('[','').replace(']',''));

                        if (refItemLength && refNum <= refItemLength) {
                            return '<a class="item-link-ref" tabindex="0" aria-expanded="false">' + i + '</a>';
                        } else {
                            return i;
                        }
                        
                    }) || '';
                }
            });
        }
    }

    removeElement() {
        // re-check selector
        this.refLink = document.querySelectorAll<HTMLElement>(this.refLinkSelector);
        this.refPoWrap = document.querySelectorAll<HTMLElement>(this.refPoWrapSelector);

        this.refLink?.forEach((el) => {
            el.classList.remove('active');
            el.setAttribute('aria-expanded', 'false');
        });
        
        this.refPoWrap?.forEach((el) => {
            el.remove();
        });
    }

    shouldRemoveElement(target: HTMLElement) {
        // re-check selector
        this.refLink = document.querySelectorAll<HTMLElement>(this.refLinkSelector);
        this.refPoWrap = document.querySelectorAll<HTMLElement>(this.refPoWrapSelector);

        if (!this.refPoWrap?.item(0)?.isSameNode(target) && !this.refPoWrap?.item(0)?.contains(target)){
            this.removeElement();
        }
    }

    addEvents() {
        document.addEventListener('mouseup', (e) => {
            const target = e.target as HTMLElement;

            this.shouldRemoveElement(target);
        });

        window.addEventListener('resize', () => {
            // re-check selector
            this.refLink = document.querySelectorAll<HTMLElement>(this.refLinkSelector);
            this.refPoWrap = document.querySelectorAll<HTMLElement>(this.refPoWrapSelector);

            this.refLink?.forEach((el) => {
                el.classList.remove('active');
            });
            this.refPoWrap?.forEach((el) => {
                el.remove();
            });
        });

        window.addEventListener('scroll', () => {
            // re-check selector
            this.refLink = document.querySelectorAll<HTMLElement>(this.refLinkSelector);
            this.refPoWrap = document.querySelectorAll<HTMLElement>(this.refPoWrapSelector);

            this.refLink?.forEach((el) => {
                el.classList.remove('active');
            });
            this.refPoWrap?.forEach((el) => {
                el.remove();
            });
        });
    }

    handleFocusOnTooltip(event: FocusEvent) {
        const el = document.querySelector<HTMLElement>('.ref-po-wrap')
  
        if (el && !el.contains(event.target as Node)) {
          this.removeElement();
          document.removeEventListener('focusin', this.handleFocusOnTooltip);
        }
    }
}

const referenceTooltips = new ReferenceTooltips({
    wrapRefLinkSelector: '#page p, #page table, #page li, #page .chart-caption',
    refLinkSelector: '.item-link-ref',
    refPoWrapSelector: '.ref-po-wrap',
    mainSelector: '.etr-main',
    sectionPageSelector: '.section-start-page',
    refItemSelector: '.list-se-refs .item-se-row .item-se-ref',
    sectionMenuSelector: '.section-menu',
});

export default ReferenceTooltips;
export { referenceTooltips };
