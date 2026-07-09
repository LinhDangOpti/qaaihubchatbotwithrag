import { justifiedGallery } from "./justifiedGallery";

import lightGallery from 'lightgallery';
import Zoom from 'lightgallery/plugins/zoom';
import Thumbnail from 'lightgallery/plugins/thumbnail';

interface GalleryElement extends HTMLElement {
    _lgInstance?: any;
    _layoutOption?: object;
    _lightboxOption?: object;
}

class Gallery {
    el: GalleryElement;
    isJustify: boolean = false;
    isInline: boolean = true;
    resizeHandler: (() => void) | null = null;

    private onContainerResize!: EventListener;
    private onBeforeOpen!: EventListener;
    private onAfterOpen!: EventListener;
    private onBeforeClose!: EventListener;
    private onAfterClose!: EventListener;

    constructor(el: GalleryElement) {
        this.el = el;
    }

    init() {
        this.setImageUrl(this.el);

        // check class on wrapper or within wrapper (some templates add the class to a child element)
        this.isJustify = this.el.classList.contains('justified-gallery');
        this.isInline = this.el.classList.contains('inline-gallery');

        const lightboxOption = this.buildLightboxOptions();
        const layoutOption = this.isJustify
            ? {
                rowHeight: 150,
                margins: 8,
                lastRow: "nojustify",
                animate: true
            } : {};
        this.el._layoutOption = layoutOption;
        this.el._lightboxOption = lightboxOption;

        this.createLightGallery(this.el, this.isInline, this.isJustify, layoutOption, lightboxOption);

        this.resizeHandler = this.debounce(() => {
            if (!this.isInline) {
                this.el._lgInstance?.closeGallery();
                setTimeout(() => {
                    this.el._lgInstance?.destroy(true);
                    this.el._lgInstance = undefined;
                    enableScroll();
                    this.detachEvents();

                    // new
                    const galleryEl = lightGallery(this.el, this.buildLightboxOptions());
                    this.el._lgInstance = galleryEl;
                    this.attachEvents(galleryEl);
                }, 350);
            }

            if (this.isJustify) {
                justifiedGallery(this.el, this.el._layoutOption);
            }
        }, 350);

        window.addEventListener("resize", this.resizeHandler);
    }

    buildLightboxOptions() {
        let lightboxOptions: object;

        if (this.isInline) {
            lightboxOptions = {
                isInline: true,
                licenseKey: window.lgLicense,
                plugins: [Zoom, Thumbnail],
                container: this.el,
                selector: ".egallery-item",
                slideDelay: 50,
                speed: 200,
                loop: true,
                dynamic: false,
                hash: false,
                closable: false,
                showMaximizeIcon: true,
                alignThumbnails: 'middle',
                // appendSubHtmlTo: ".lg-item",
                thumbWidth: 80,
                thumbHeight: "80px",
                thumbMargin: 8,
                download: false,
                enableDrag: true,
                zoom: true,
                infiniteZoom: false,
                animateThumb: true,
                currentPagerPosition: 'middle',
                swipeThreshold: 50,
                closeOnTap: false,
                allowMediaOverlap: false,
            };
        } else {
            lightboxOptions = {
                isInline: false,
                licenseKey: window.lgLicense,
                plugins: [Zoom, Thumbnail],
                selector: '.egallery-item',
                mode: 'lg-slide',
                slideDelay: 50,
                speed: 200,
                loop: true,
                closable: true,
                escKey: true,
                keyPress: true,
                controls: true,
                download: false,
                backdropDuration: 100,
                thumbnail: true,
                zoomFromOrigin: false,
                allowMediaOverlap: false,
                toggleThumb: false,
                alignThumbnails: 'middle',
                thumbWidth: window.innerWidth >= 768 && window.innerHeight >= 768 ? 136 : 80,
                thumbHeight: window.innerWidth >= 768 && window.innerHeight >= 768 ? '136px' : '80px',
                thumbnailSwipeThreshold: 10,
                thumbMargin: 8,
                zoom: true,
                actualSize: true,
                actualSizeIcons: {
                    zoomIn: 'lg-zoom-in',
                    zoomOut: 'lg-zoom-out'
                },
                enableZoomAfter: 300,
                infiniteZoom: false,
                scale: 1,
                showZoomInOutIcons: false,
                enableDrag: true,
                enableSwipe: true,
                animateThumb: true,
                enableThumbDrag: true, 
                enableThumbSwipe: true,
                swipeThreshold: 50,
                counter: true,
                mobileSettings: {
                    controls: true,
                    showCloseIcon: true,
                },
                currentPagerPosition: 'middle',
                closeOnTap: false,
            };
        }

        return lightboxOptions;
    }

    createLightGallery(
        el: GalleryElement,
        isInline: boolean,
        isJustify: boolean,
        layoutOption: object,
        lightboxOption: object
    ) {
        if (!el) return;

        // ensure images are loaded before layout
        const images = Array.from(el.querySelectorAll('img'));

        const loadPromises = images.map(img => {
            if (img.complete) return Promise.resolve();
            return new Promise<void>((resolve) => {
                img.onload = () => resolve();
                img.onerror = () => resolve();
            });
        });

        Promise.all(loadPromises).then(() => {
            el.classList.add('init');
            if (isJustify) {
                justifiedGallery(el, layoutOption);
            }
            const galleryEl = lightGallery(el, lightboxOption);
            el._lgInstance = galleryEl;
            this.attachEvents(galleryEl);
            if (isInline) {
                galleryEl.openGallery();
            }
        });
    }

    setImageUrl(wrapper: HTMLElement) {
        const items = wrapper.querySelectorAll<HTMLAnchorElement>('.egallery-item');

        items.forEach(a => {
            const img = a.querySelector<HTMLImageElement>('img');
            if (!img) return;

            // remove lazyload class
            img.classList.remove('lazyload');

            const srcsetAttr = img.getAttribute('data-srcset') || '';
            const dataSrc = img.getAttribute('data-src') || img.getAttribute('src') || '';

            let thumbUrl = dataSrc;
            let largestUrl = dataSrc;

            const parsed: { url: string; width: number }[] = [];

            if (srcsetAttr) {
                const re = /(\S+)\s+(\d+)w/g;
                let match: RegExpExecArray | null;

                while ((match = re.exec(srcsetAttr)) !== null) {
                    const url = match[1];
                    const width = parseInt(match[2], 10);
                    if (!isNaN(width)) {
                        parsed.push({ url, width });
                    }
                }
            }

            if (parsed.length > 0) {
                const w375 = parsed.find(x => x.width === 375);
                if (w375) {
                    thumbUrl = w375.url;
                } else {
                    thumbUrl = parsed.reduce((min, cur) =>
                        cur.width < min.width ? cur : min
                    ).url;
                }

                const screenWidth = window.innerWidth;
                let target = 1920;
                if (screenWidth < 540) target = 700;
                else if (screenWidth < 960) target = 1200;
                else if (screenWidth < 1200) target = 1440;
                else if (screenWidth < 1600) target = 1920;
                else target = 3840;

                // pick closest width to target
                const bestMatch = parsed.reduce((prev, cur) =>
                    Math.abs(cur.width - target) < Math.abs(prev.width - target) ? cur : prev
                );

                largestUrl = bestMatch.url;
                // a.setAttribute("data-responsive", srcsetAttr);
            } else {
                thumbUrl = dataSrc;
                largestUrl = dataSrc;
            }

            img.removeAttribute('data-src');
            img.removeAttribute('data-srcset');

            img.src = thumbUrl;
            a.href = largestUrl;
        });
    }

    destroy() {
        this.el._lgInstance?.destroy(true);
        this.el._lgInstance = undefined;
        this.el._layoutOption = undefined;
        this.el._lightboxOption = undefined;

        if (this.resizeHandler) {
            window.removeEventListener("resize", this.resizeHandler);
            this.resizeHandler = null;
        }
    }
    destroyGallery() {
        this.destroy();
    }

    debounce(func: Function, wait: number) {
        let timeout: number | undefined;
        return (...args: any[]) => {
            clearTimeout(timeout);
            timeout = window.setTimeout(() => func.apply(this, args), wait);
        };
    }

    attachEvents(galleryEl: any) {

        // store handlers

        this.onContainerResize = () => {
            if (this.isInline) {
                const container = this.el.querySelector('.lg-container');
                const isDefaultInline = container?.classList.contains('lg-inline');

                if (isDefaultInline) {
                    enableScroll();
                } else {
                    disableScroll();
                }
            }
        };
        this.onBeforeOpen = () => {
            disableScroll();
        }
        this.onAfterOpen = () => {
            disableScroll();
        }
        this.onBeforeClose = () => {
            enableScroll();
        }
        this.onAfterClose = () => {
            enableScroll();
        }

        // attach
        this.el.addEventListener('lgContainerResize', this.onContainerResize, true);

        if (!this.isInline) {
            this.el.addEventListener('lgBeforeOpen', this.onBeforeOpen, true);
            this.el.addEventListener('lgAfterOpen', this.onAfterOpen, true);
            this.el.addEventListener('lgBeforeClose', this.onBeforeClose, true);
            this.el.addEventListener('lgAfterClose', this.onAfterClose, true);
        }
    }
    detachEvents() {
        this.el.removeEventListener('lgContainerResize', this.onContainerResize, true);
        this.el.removeEventListener('lgBeforeOpen', this.onBeforeOpen, true);
        this.el.removeEventListener('lgAfterClose', this.onAfterClose, true);
    }
}

document
    .querySelectorAll<GalleryElement>('.egallery-wrap')
    .forEach(el => {
        const gallery = new Gallery(el);
        gallery.init();
    });


const prevent = (e: Event) => e.preventDefault();

const disableScroll = () => {
    window.addEventListener('wheel', prevent, { passive: false });
    window.addEventListener('touchmove', prevent, { passive: false });
};

const enableScroll = () => {
    window.removeEventListener('wheel', prevent);
    window.removeEventListener('touchmove', prevent);
};

// export default Gallery;
