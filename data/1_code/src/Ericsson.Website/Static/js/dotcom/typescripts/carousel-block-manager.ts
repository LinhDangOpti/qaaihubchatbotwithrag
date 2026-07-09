import Swiper from 'swiper';
import { Navigation, Pagination, Autoplay, A11y, Keyboard } from 'swiper/modules';
import Modal from '../../eds-modules/modal.js';
import uniqueId from "./eri-unique-id";
import { duplicateItemIfNotEnoughSlides } from './helpers/carousel-helpers';
import LoopEnhancePlugin from './helpers/swiper-loop-enhance-plugin';

const shortenDescriptionInList = (swapper?: HTMLElement) => {
    const tiles = swapper?.querySelectorAll<HTMLElement>(".carousel-item");

    tiles && tiles.forEach((tile) => {
        shortenDescription(tile);
    });
}

function shortenDescription(tile: HTMLElement) {
    const heading = tile.querySelector<HTMLElement>('.carousel-item__heading');
    const description = tile.querySelector<HTMLElement>('.carousel-item__description');

    // reset height
    description?.style.removeProperty('min-height');
    description?.style.removeProperty('max-height');

    if (!description?.textContent?.trim()
        || (!isOverflown(tile)
            && !isOverflown(heading)
            && !isOverflown(description))) {
        removeReadMoreButton(tile);

        return;
    }

    const contentSlide = tile.querySelector<HTMLElement>(".content-slide");
    const contentSlideComputedStyle = contentSlide && getComputedStyle(contentSlide);
    const contentSlidePaddingTop = Number.parseFloat(contentSlideComputedStyle?.paddingTop || '0');
    const contentSlidePaddingBottom = Number.parseFloat(contentSlideComputedStyle?.paddingBottom || '0');
    const contentSlideHeight = Number.parseFloat(contentSlideComputedStyle?.height || '0');
    const descriptionComputedStyle = description && getComputedStyle(description);
    const descLineHeight = Number.parseFloat(descriptionComputedStyle?.lineHeight || '0');
    const descMargin = Number.parseFloat(descriptionComputedStyle?.marginBottom || '0');
    const button = tile.querySelector<HTMLElement>(".carousel-item__button");
    const buttonComputedStyle = button && getComputedStyle(button);
    const buttonHeight = Number.parseFloat(buttonComputedStyle?.height || '0');
    const headingComputedStyle = heading && getComputedStyle(heading);
    const headingMargin = Number.parseFloat(headingComputedStyle?.marginBottom || '0');
    const headingHeight = heading?.scrollHeight || 0;
    let needReadMore = false;
    let descMaxHeight = contentSlideHeight
        - headingHeight
        - headingMargin
        - descMargin
        - buttonHeight
        - contentSlidePaddingTop
        - contentSlidePaddingBottom;
    if (descMaxHeight < descLineHeight) {
        console.log(descMaxHeight, descLineHeight);
        descMaxHeight = 0;
    } else {
        needReadMore = true; // show see more only if there's space for description
    }
    const roundUpDescHeight = Math.floor((descMaxHeight / descLineHeight)) * descLineHeight; // avoid cutting at middle of the line

    description.style.minHeight = `${roundUpDescHeight}px`;
    description.style.maxHeight = `${roundUpDescHeight}px`;

    const buttonReadMore = tile.querySelector<HTMLElement>(".open-readmore");

    if (!buttonReadMore && needReadMore) {
        appendReadMoreButton(tile, description);
    } else if(!needReadMore) {
        removeReadMoreButton(tile);
    }
}

function removeReadMoreButton(tile: HTMLElement) {
    const button = tile.querySelector<HTMLElement>(".open-readmore");
    
    button?.remove();
}

function isOverflown(element) {
    return element.scrollHeight - element.clientHeight > 3; // firefox renders japanese characters with scrollHeight greater than clientHeight for up to 2px
}

function appendReadMoreButton(tile: HTMLElement, description: HTMLElement) {
    const hiddenDescriptionId = `hiddenDescription_${uniqueId()}`;

    const hiddenDescriptionContainer = document.createElement('div');

    hiddenDescriptionContainer.className = "modal__content modal__content--hidden carousel-item__hidden";
    hiddenDescriptionContainer.id = hiddenDescriptionId;
    hiddenDescriptionContainer.setAttribute("data-keyboard", "false");
    hiddenDescriptionContainer.setAttribute("data-backdrop", "static");

    const p = document.createElement('p');
    p.className = "ws-prewrap mb-0 mt-3";

    p.textContent = description.textContent;
    hiddenDescriptionContainer.append(p);
    tile.append(hiddenDescriptionContainer);

    const readMore = `<a class="modal__open btn--close modal__open btn--close open-readmore" data-modal="${hiddenDescriptionId}" href="#">...</a>`;
    description.insertAdjacentHTML('afterend', readMore);

    Modal.init();
}

function initializeSliders() {
    // disable focus element
    const disableFocusEl = (swiper) => {
        // Navigation
        const { nextEl, prevEl } = swiper.navigation || {};

        if(prevEl && nextEl) {
            nextEl.tabIndex = -1;
            prevEl.tabIndex = -1;
        }

        // Pagination
        const { bullets } = swiper.pagination || {};
        bullets && bullets.forEach(bullet => {
            bullet.tabIndex = -1;
        });
    };

    const handleCarouselWhenChangeModel = (swiper: Swiper) => {
        // reading read more element exist before use
        const readMore = swiper.el.querySelector<HTMLElement>(".open-readmore");

        if(!readMore) return;

        const modelDescriptionId = readMore.dataset.modal;
        const modelDescriptionElem = document.querySelector(`#${modelDescriptionId}`);

        // if model doesn't exist, ignore
        if(!modelDescriptionElem) {
            return;
        }

        const modelWindow = modelDescriptionElem.closest<HTMLElement>('.modal__window');
        const isAttachedModelCloseEvent = modelWindow?.dataset.attachedModelCloseEvent;
        const isAttachedModelOpenEvent = modelWindow?.dataset.attachedModelOpenEvent;

        // if model window doesn't exist, ignore
        if(!modelWindow) {
            return;
        }

        const wrapper = swiper.el.closest<HTMLElement>(".carousel-container");

        if(!isAttachedModelCloseEvent) {
            modelWindow.addEventListener('modalClose', () => {
                const isPaused = wrapper?.classList.contains("paused");

                if(!isPaused) {
                    swiper.autoplay.start();
                }
            });
            
            modelWindow.dataset.attachedModelCloseEvent = 'true';
        }

        if(!isAttachedModelOpenEvent) {
            modelWindow.addEventListener('modalOpen', () => {
                swiper.autoplay.stop();
            });

            modelWindow.dataset.attachedModelOpenEvent = 'true';
        }
    };

    const swiperElements = document.querySelectorAll<HTMLElement>('.carousel-block');

    swiperElements.forEach((swiperElement) => {
        const wrapper = swiperElement.closest<HTMLElement>('.carousel-block-container');

        duplicateItemIfNotEnoughSlides(swiperElement);

        new Swiper(swiperElement, {
            slidesPerView: "auto",
            centeredSlides: true,
            loop: true,
            speed: 500,
            modules: [Navigation, Pagination, Autoplay, A11y, Keyboard, LoopEnhancePlugin],
            navigation: {
                nextEl: wrapper?.querySelector<HTMLElement>(".swiper-button-next"),
                prevEl: wrapper?.querySelector<HTMLElement>(".swiper-button-prev"),
            },
            loopEnhancePlugin: {
              enableTrackingViewPort: true,
            },
            breakpoints: {
                1200: {
                    spaceBetween: 32,
                },
            },
            pagination: {
                el: wrapper?.querySelector<HTMLElement>(".swiper-pagination"),
                clickable: false,
            },
            autoplay: {
                delay: 6000,
                disableOnInteraction: false,
            },
            on: {
                init: (swiper) => {
                    // shorten description
                    shortenDescriptionInList(swiper.el);

                    window.requestAnimationFrame(() => {
                        handleCarouselWhenChangeModel(swiper);
                    });
                },
                resize: (swiper) => {
                    shortenDescriptionInList(swiper.el);

                    window.requestAnimationFrame(() => {
                        handleCarouselWhenChangeModel(swiper);
                    });
                },
                click: (swiper, event) => {
                    const target = event.target as HTMLElement;
    
                    if (target.classList && target.classList.contains('open-readmore')) {
                        swiper.autoplay.stop();
                    }
                },
                afterInit: (swiper) => {
                    disableFocusEl(swiper);
                },
                paginationUpdate: (swiper) => {
                    disableFocusEl(swiper);
                },
                visibleChange: (swiper, isVisible) => {
                    const wrapper = swiper.el.closest<HTMLElement>(".carousel-container");
                    const isPaused = wrapper?.classList.contains("paused");

                    if (isVisible) {
                        // don't run animation if the carousel is paused is already paused
                        if (!isPaused) {
                            swiper.autoplay.start();
                        }
                    } else {
                        swiper.autoplay.stop();
                    }
                }
            },
        });
    });
}

initializeSliders();
