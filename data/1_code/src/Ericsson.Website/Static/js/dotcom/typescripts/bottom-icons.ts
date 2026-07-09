import { navigateByArrows } from "./globalization-util";

interface BottomIconsModel {
    init: () => void;
    toggleShareIcons: () => void;
    fixIconsOnScroll: () => void;
    positioningIcons: () => void;
}

const bottomIcons: BottomIconsModel = {
    init() {
        this.toggleShareIcons();
        this.positioningIcons();
        navigateByArrows();
    },
    toggleShareIcons() {
        const wrapper = document.querySelector(".sticky-share-fn") as HTMLElement;
        const toggle = document.querySelector(".sticky-share-fn__toggle") as HTMLElement;
        const links = document.querySelectorAll('.share-fn-item__link');

        if (wrapper && toggle && links.length > 0) {
            toggle.addEventListener('click', function (e) {
                e.preventDefault();
                wrapper.classList.toggle("active");

                if (wrapper.classList.contains("active")) {
                    toggle.setAttribute("title", "Close");
                    links.forEach(function (link) {
                        (link as HTMLElement).setAttribute('tabindex', '0');
                    });
                } else {
                    toggle.setAttribute("title", "Share this page");
                    links.forEach(function (link) {
                        (link as HTMLElement).setAttribute('tabindex', '-1');
                    });
                }
            });

            wrapper.addEventListener('focusout', e => {
                if (!wrapper.contains(e.relatedTarget as Node)) {
                    wrapper.classList.remove("active");
                    toggle.setAttribute("title", "Share this page");
                    links.forEach(function (link) {
                        (link as HTMLElement).setAttribute('tabindex', '-1');
                    });
                }
            });
        } else {
            document.body.classList.add("no-sticky-share");
        }
    },
    fixIconsOnScroll() {
        const elements = ['.sticky-share-fn', '.avaamo__icon', '.sticky-feedback-fet', '.pause-element', '.facade-chatbot-icon'];
        const footer = document.querySelector('.footer-container') || document.querySelector('.mini-footer');

        if (!footer) return;

        const footerElement = footer as HTMLElement;
        const fot = footerElement.getBoundingClientRect().top + window.scrollY;
        const fh = footerElement.offsetHeight;
        const wH = Math.max(document.documentElement.clientHeight, window.innerHeight || 0);
        const wW = Math.max(document.documentElement.clientWidth, window.innerWidth || 0);
        const wS = window.scrollY;
        const btm = wW >= 1200 ? 28 : 16;

        for (const item of elements) {
            const elementsList = document.querySelectorAll(item);

            elementsList.forEach((el) => {
                const htmlElement = el as HTMLElement; 
                if (wS + wH - fot <= 0) {
                    htmlElement.style.cssText = '';  // Reset style
                } else if (item === '.pause-element') {
                    htmlElement.style.position = 'absolute';
                    htmlElement.style.bottom = `${fh + btm + 58}px`;
                    htmlElement.style.setProperty('position', 'absolute', 'important');
                    htmlElement.style.setProperty('bottom', `${fh + btm + 58}px`, 'important');
                } else {
                    htmlElement.style.position = 'absolute';
                    htmlElement.style.bottom = `${fh + btm}px`;
                    htmlElement.style.setProperty('position', 'absolute', 'important');
                    htmlElement.style.setProperty('bottom', `${fh + btm}px`, 'important');
                }
            });
        }
    },
    positioningIcons() {
        const footerContainers = document.querySelectorAll<HTMLElement>('.footer-container');
        const miniFooters = document.querySelectorAll<HTMLElement>('.mini-footer');

        if (footerContainers.length > 0 || miniFooters.length > 0) {
            this.fixIconsOnScroll();

            window.addEventListener('scroll', this.fixIconsOnScroll.bind(this));
            window.addEventListener('resize', this.fixIconsOnScroll.bind(this));

            const resizeFooter = new ResizeObserver(() => { this.fixIconsOnScroll(); });

            if (miniFooters.length > 0) resizeFooter.observe(miniFooters[0]);
            if (footerContainers.length > 0) resizeFooter.observe(footerContainers[0]);
        }
    }
}

bottomIcons.init();

export { bottomIcons };
