import Swiper from 'swiper';
import { Navigation, Pagination, Autoplay, A11y, Keyboard } from 'swiper/modules';
import LoopEnhancePlugin from './helpers/swiper-loop-enhance-plugin';
import { duplicateItemIfNotEnoughSlides } from './helpers/carousel-helpers';

//checkMobile
//const isDesktop = Math.max(document.documentElement.clientWidth, window.innerWidth || 0) > 640 ? true : false;
const screenWidth = Math.max(document.documentElement.clientWidth, window.innerWidth || 0);

const maxHeight = getMaxHeight();
const lineHeight = 28;
const windowAny = window as any;
const slideChangeTime = 6000;
function getMaxHeight() {
    if (screenWidth > 640) {
        return 300;
    } else if (screenWidth > 320) {
        return 250;
    }
    return 100;
}

function shortenDescriptionHero(title: HTMLElement, description: HTMLElement) {
    const currentTitleHeight = title.clientHeight || 0;

    if (currentTitleHeight >= maxHeight) {
        description.setAttribute('style', 'display: none');
        title.classList.add('pd-bottom');
    } else {
        const desHeight = maxHeight - currentTitleHeight;
        const line = Math.floor(desHeight / lineHeight);
        
        description.setAttribute('style', `max-height: ${desHeight}px; -webkit-line-clamp: ${line}; display: ''`);
    }
}
function initializeSliders() {
    // disable focus element
    const disableFocusEl = (swiper) => {
        // Navigation
        const { nextEl, prevEl } = swiper.navigation || {};

        if (prevEl && nextEl) {
            nextEl.tabIndex = -1;
            prevEl.tabIndex = -1;
        }

        // Pagination
        const { bullets } = swiper.pagination || {};
        bullets && bullets.forEach(bullet => {
            bullet.tabIndex = -1;
        });
    };
    //init lazyload image for others slides
    const renderSlideImage = (swiper) => {
        const windowAny = (window as any);
        if (!swiper.el["loaded"]) {
            const lazyImages = swiper.el.querySelectorAll('.lazyload-holder');
            if (!lazyImages.length) {
                return;
            }
            swiper.el.setAttribute('loaded', true)
            lazyImages.forEach(el => {
                el.classList.add('lazyload');
                el.classList.remove('lazyload-holder');
            });
            windowAny.lazySizes.init();
        }

    }

    // swiper initialize
    const swiperElements = document.querySelectorAll<HTMLElement>('.carousel-hero-block');

    swiperElements.forEach(swiperElement => {
        const wrapper = swiperElement.closest<HTMLElement>('.carousel-container');

        duplicateItemIfNotEnoughSlides(swiperElement);

        const swiper = new Swiper(swiperElement, {
            slidesPerView: "auto",
            centeredSlides: true,
            loop: true,
            speed: 500,
            modules: [Navigation, Pagination, Autoplay, A11y, Keyboard, LoopEnhancePlugin],
            navigation: {
                nextEl: wrapper?.querySelector<HTMLElement>(".swiper-button-next"),
                prevEl: wrapper?.querySelector<HTMLElement>(".swiper-button-prev"),
            },
            pagination: {
                el: wrapper?.querySelector<HTMLElement>(".swiper-pagination"),
                clickable: false
            },
            loopEnhancePlugin: {
                enableTrackingViewPort: true,
            },
            autoplay: {
                delay: slideChangeTime,
                disableOnInteraction: false,
            },
            on: {
                slideChange: (swiper) => {
                    const activeSlide = swiper.slides[swiper.activeIndex];
                    const isFirstSlide = activeSlide.classList.contains('first-slide')
                    if (!isFirstSlide) {
                        renderSlideImage(swiper);
                    }
                },
                init: (swiper) => {
                    // initialized Hero
                    const tiles = swiper.el.querySelectorAll<HTMLElement>(".carousel-hero-item");
    
                    setTimeout(() => {
                        tiles.forEach((tile: HTMLElement) => {
                            const title = tile.querySelector<HTMLElement>('.carousel-hero-item__heading');
                            const description = tile.querySelector<HTMLElement>('.carousel-hero-item__description');
                            const button = tile.querySelector<HTMLElement>('.carousel-hero-item__buttton');
    
                            title && description && shortenDescriptionHero(title, description);
    
                            // add class to set margin between title and button when description is null
                            if(title && button && !description) {
                                title.classList.add('carousel-hero_item__heading__nodesc');
                                button.classList.add('carousel-hero_item__button__nodesc');
                            }
                        });
                    }, 50);
                },
                afterInit: (swiper) => {
                    disableFocusEl(swiper);
                    // if is mobile delay render
                    if (windowAny.innerWidth < 768) {
                        setTimeout(() => {
                            renderSlideImage(swiper);
                        }, slideChangeTime - 1000);
                    } else {
                        renderSlideImage(swiper);
                    }
    
                },
                paginationUpdate: (swiper) => {
                    disableFocusEl(swiper);
                }
            },
        });
    });
}
initializeSliders();