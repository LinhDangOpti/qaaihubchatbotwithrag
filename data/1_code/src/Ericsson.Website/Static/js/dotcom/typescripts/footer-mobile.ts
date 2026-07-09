/*
 * This file is used by an external system that does not use Jquery. Please use pure JavaScript only
 */
const FooterMobile = {
    init(){
        this.addFooterElement();
        this.showExpandCollapse();
        window.addEventListener('resize', this.showExpandCollapse.bind(this), true);
    },
    show(elem: Element | null) {
        if (elem) {
            elem.closest('.footer-links')?.classList.add('always-show');
        }
    },    
    expandHandler(event: Event) {
        const content = (event.currentTarget as Element)?.nextElementSibling;
        content?.closest('.footer-links')?.classList.toggle("open");
    },    
    addEvent(el: Element, type: string, handler: EventListenerOrEventListenerObject) {
        el.addEventListener(type, handler as EventListener);
    },    
    removeEvent(el: Element, type: string, handler: EventListenerOrEventListenerObject) {
        el.removeEventListener(type, handler as EventListener);
    },
    showExpandCollapse() {
        const screenWidth: number = Math.max(document.documentElement.clientWidth, window.innerWidth || 0);
        const selectors: NodeListOf<Element> = document.querySelectorAll(".footer-content .footer-links-item");
    
        if (screenWidth < 640) {
            selectors.forEach((item: Element) => {
                const contentTitle: string = (item.querySelector(".content-title") as Element)?.textContent || "";
                if (contentTitle.trim() === "") {
                    this.show(item.querySelector(".content") as Element);
                } else {
                    this.removeEvent(item, 'click', this.expandHandler);
                    this.addEvent(item.querySelector(".content-title") as Element, 'click', this.expandHandler);
                }
            });
        } else {
            selectors.forEach((item: Element) => {
                const contentTitle: string = (item.querySelector(".content-title") as Element)?.textContent || "";
                if (contentTitle.trim() === "") {
                    this.show(item.querySelector(".content") as Element);
                }
                (item.closest('.footer-links') as Element)?.classList.remove("open");
                this.removeEvent(item.querySelector(".content-title") as Element, 'click', this.expandHandler);
            });
        }
    },
    addFooterElement(): void {
        if (this.readCookie('FromCountry') === 'China') {
            // Insert china CDN element after bottom links (just before copyright span)
            fetch('/api/getchinafooter')
                .then(res => res.text())
                .then(data => {
                    const chinaICPfooter = document.getElementById("chinaIcpFooter");
                    chinaICPfooter!.innerHTML = data;
                });         
        }
    },    
    readCookie(name: string): string | null {
        const nameEQ = name + "=";
        const ca: string[] = document.cookie.split(';');
        for (let i = 0; i < ca.length; i++) {
            let c = ca[i];
            while (c.charAt(0) === ' ') c = c.substring(1, c.length);
            if (c.indexOf(nameEQ) === 0) return c.substring(nameEQ.length, c.length);
        }
        return null;
    }
};

(function() {    
    FooterMobile.init();
})();

export {}