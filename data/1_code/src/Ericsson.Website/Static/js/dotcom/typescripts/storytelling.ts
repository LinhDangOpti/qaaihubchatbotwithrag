import Breadcrumbs from '../../eds-modules/breadcrumbs.js';

interface StorytellingConfigModel {
    blockParallaxSelector: string;
    enableParallax: boolean;
}

class Storytelling {
    blockParallaxSelector: string;
    blockParallax: NodeListOf<HTMLElement>;
    enableParallax: boolean;

    /**
     * Initializes a new instance of the Storytelling class.
     *
     * @param {StorytellingConfigModel} config - Configuration object for the Storytelling instance.
     * @param {string} config.blockParallaxSelector - The CSS selector for the parallax blocks.
     * @param {boolean} config.enableParallax - Flag to enable or disable parallax effect.
     */
    constructor({
        blockParallaxSelector,
        enableParallax
    }: StorytellingConfigModel) {
        this.blockParallaxSelector = blockParallaxSelector;
        this.blockParallax = document.querySelectorAll<HTMLElement>(this.blockParallaxSelector);
        this.enableParallax = enableParallax;

        this.init();
    }

    /**
     * Initializes the Storytelling instance.
     * Runs all the initial setup functions for the storytelling page.
     * @returns {void}
     */
    init() {
        this.startFromTop();
        this.removeLoadingIcon();
        this.relocatePageContent();
        this.changePositionBreadcrumbs();
        this.setupHeroButton();
        this.enableParallaxOnDesktop();
        this.registerEvent();
        this.addFadeInToBlock();
    }

    /**
     * Adds a fade-in effect to specified blocks.
     * 
     * This function applies a fade-in effect to elements matching the 
     * '.strtl-animate' selector. It initially adds the effect after a 
     * set timeout and subsequently adds the effect when the window 
     * is scrolled.
     */
    addFadeInToBlock() {
        setTimeout((() => {
            this.addFadeInEffectToBlock('.strtl-animate');
        }), 1500);

        window.addEventListener('scroll', () => {
            this.addFadeInEffectToBlock('.strtl-animate');
        });
    }

    /**
     * Adds a fade-in animation to elements within the viewport.
     * 
     * This function iterates over all elements matching the provided selector and checks if 
     * each element is within the visible area of the viewport. If an element is within 
     * the viewport, it adds the "animate-fadeIn" class to the element, triggering a fade-in 
     * animation effect.
     *
     * @param {string} blockSelector - The CSS selector for the blocks to apply the fade-in effect.
     */
    addFadeInEffectToBlock(blockSelector: string) {
        const block = document.querySelectorAll<HTMLElement>(blockSelector);

        block.forEach((el) => {
            const blockOffsetTop = el.getBoundingClientRect().top + window.scrollY;

            if (window.scrollY + window.innerHeight > blockOffsetTop) {
                el.classList.add("animate-fadeIn");
            }
        });
    }

    /**
     * Registers various event listeners for scroll, resize, pause, and start events.
     * 
     * This function sets up event listeners for the window to handle different actions
     * based on user interactions or window state changes:
     * 
     * - On scroll: Checks if the window width is 1024px or greater and the parallax effect
     *   is enabled. If so, it removes block transitions and applies the parallax effect.
     * 
     * - On resize: Similar to the scroll event, it checks the window width and parallax
     *   state to decide whether to apply or remove the parallax effect.
     * 
     * - On pause event: Disables the parallax effect and stops the arrow down animation.
     * 
     * - On start event: Enables the parallax effect and, if applicable, starts the 
     *   arrow down animation.
     */
    registerEvent() {
        // onscroll
        window.addEventListener('scroll',() => {
            if (window.innerWidth >= 1024 && this.enableParallax){
                this.removeBlockTransition();
                this.makeBlockParallax(true);
            }
        });

        // onresize
        window.addEventListener("resize", () => {
            if (window.innerWidth >= 1024 && this.enableParallax){
                this.removeBlockTransition();
                this.makeBlockParallax(true);
            } else {
                this.makeBlockParallax(false);
            }
        });

        // pause event
        window.addEventListener('pauseMovingElemEvent', () => {
            this.enableParallax = false;
            this.makeBlockParallax(this.enableParallax);
            this.stopArrowDownAnimation();
        });

        // start event
        window.addEventListener('startMovingElemEvent', () => {
            this.enableParallax = true;

            if (window.innerWidth >= 1024) this.makeBlockParallax(this.enableParallax);

            this.startArrowDownAnimation();
        });
        
        // print event
        window.addEventListener('beforeprint', () => {
            this.removeBlockTransformAnimation();
        });
    }

    /**
     * Removes the smooth transition class from the parallax blocks and the no-parallax class from the page element.
     * This function is called when the user starts scrolling or resizes the window above 1024px.
     * The purpose of this function is to enable the parallax effect by removing the transition style.
     */
    removeBlockTransition() {
        document.querySelector<HTMLElement>('#page')?.classList.remove('no-parallax');

        this.blockParallax.forEach((block) => {
            block.classList.remove('smooth-transform');
        });
    }

    /**
     * Removes the block transform animation for print preview as this will make text overlap
     */
    removeBlockTransformAnimation() {
        this.blockParallax.forEach((block: HTMLElement) => {
            block.style.transform = 'none';
        })
    }

    /**
     * Stops the animation on the arrow down icon in the hero section.
     * This function is called when the user starts scrolling or resizes the window above 1024px.
     * The purpose of this function is to stop the animation of the arrow down icon.
     */
    stopArrowDownAnimation() {
        document.querySelectorAll('.strtl-hero-btn-down').forEach((btn) => {
            const icon = btn.querySelector('.icon');

            icon && icon.classList.add('no-animation');
        });
    }

    /**
     * Starts the animation on the arrow down icon in the hero section.
     * This function is called when the user starts scrolling or resizes the window below 1024px.
     * The purpose of this function is to start the animation of the arrow down icon.
     */
    startArrowDownAnimation() {
        document.querySelectorAll('.strtl-hero-btn-down').forEach((btn) => {
            const icon = btn.querySelector('.icon');

            icon && icon.classList.remove('no-animation');
        });
    }

    /**
     * Applies or removes the parallax effect on blocks based on the enable flag.
     * 
     * When the parallax effect is enabled, this function iterates over each block
     * and calculates the necessary transformation values to create a parallax effect
     * based on the block's speed and orientation data attributes. It modifies the 
     * transform style and updates the 'data-translatey' attribute to reflect the 
     * calculated vertical translation.
     * 
     * When the parallax effect is disabled, it adds the 'no-parallax' class to the 
     * page element, adds the 'smooth-transform' class to each block, and resets 
     * the transform style and 'data-translatey' attribute to their default states.
     * 
     * @param {boolean} enable - Flag to enable or disable the parallax effect.
     */
    makeBlockParallax(enable) {
        if (enable) {
            this.blockParallax.forEach((block) => {
                const speed = block.dataset.speed;
                const orientation = block.dataset.orientation;
                const blockOffsetTop = block.getBoundingClientRect().top + window.scrollY;
                const translateY = !block.dataset.translatey ? 0 : parseInt(block.dataset.translatey);
                const y1 = (window.innerHeight > blockOffsetTop) ? window.innerHeight : blockOffsetTop;
                const y1t = (window.innerHeight > blockOffsetTop) ? window.innerHeight : (blockOffsetTop - translateY);
                const y2 = blockOffsetTop + window.innerHeight + block.clientHeight;
                const top = window.scrollY + window.innerHeight;
                const distance = top - y1t;

                if (top >= y1 && top <= y2) {
                    block.style.transform = this.getTranslateParallax(orientation, speed, distance);
                    block.setAttribute('data-translatey', `${this.getTranslateY(orientation, speed, distance)}`);
                }

                const closest = block.closest<HTMLElement>('.main-page > .block');

                if (closest) {
                    const rect = closest.getBoundingClientRect();
                    closest.style.setProperty('--parent-top', `${window.scrollY + rect.top}px`);
                    closest.style.setProperty('--display', 'block');
                }

            });
        } else {
            document.querySelector<HTMLElement>('#page')?.classList.add('no-parallax');

            this.blockParallax.forEach((block) => {
                block.classList.add('smooth-transform');
                block.style.setProperty('transform', 'none');
                block.setAttribute('data-translatey', '0');
            });
        }
    }

    /**
     * Calculates the vertical translation value based on the orientation, speed, and distance.
     *
     * This function computes the translation value in the Y-axis according to the specified
     * orientation ('up' or 'down'), the speed factor, and the given distance. If the orientation
     * is 'up', the translation value will be negative, moving the element upwards. If the orientation
     * is 'down', the translation value will be positive, moving the element downwards.
     *
     * @param {string | undefined} orientation - The orientation of the translation ('up' or 'down').
     * @param {string | undefined} speed - The speed factor for the translation. Defaults to '1' if not specified.
     * @param {number} distance - The distance over which the translation occurs.
     * @returns {number} The calculated translateY value for the element.
     */
    getTranslateY(orientation: string | undefined, speed: string | undefined, distance: number) {
        let translateY = 0;
        
        if (orientation == 'up') translateY = (distance / 100 * parseInt(speed || '1') * -1);
        else if (orientation == 'down') translateY = (distance / 100 * parseInt(speed || '1'));

        return translateY;
    }

    /**
     * Calculates the transformation string for the parallax effect.
     * 
     * This function takes the orientation, speed, and distance as parameters and returns the transformation
     * string in the format 'translate(x, y)'. The x and y values are calculated based on the orientation, speed,
     * and distance. If the orientation is 'up', the y value is negative, moving the element upwards. If the orientation
     * is 'down', the y value is positive, moving the element downwards. If the orientation is 'left' or 'right', the x
     * value is negative or positive, respectively, moving the element left or right.
     * 
     * @param {string | undefined} orientation - The orientation of the transformation ('up', 'down', 'left', or 'right').
     * @param {string | undefined} speed - The speed factor for the transformation. Defaults to '1' if not specified.
     * @param {number} distance - The distance over which the transformation occurs.
     * @returns {string} The calculated transformation string for the parallax effect.
     */
    getTranslateParallax(orientation: string | undefined, speed: string | undefined, distance: number) {
        let translate = 'translate';

        if (orientation == 'up') translate += '(0,' + (distance / 100 * parseInt(speed || '1') * -1) + 'px)';
        else if (orientation == 'down') translate += '(0,' + (distance / 100 * parseInt(speed || '1')) + 'px)';
        else if (orientation == "right") translate += '(' + (distance / 100 * parseInt(speed || '1')) + 'px,0)';
        else if (orientation == "left") translate += '(' + (distance / 100 * parseInt(speed || '1') * -1) + 'px,0)';

        return translate;
    }

    /**
     * Enables the parallax effect on desktop devices.
     * 
     * This function checks if the window width is 1024px or greater, and if so,
     * enables the parallax effect by invoking the `makeBlockParallax` method with
     * a true flag.
     */
    enableParallaxOnDesktop() {
        if (window.innerWidth >= 1024) this.makeBlockParallax(true);
    }

    /**
     * Sets up the hero button in the storytelling section.
     * 
     * This function inserts a downward arrow button at the end of each element matching 
     * the '.storytellinghero' selector. The button, when clicked, smoothly scrolls the 
     * page to the next section by adding the client height of the closest storytelling 
     * hero element plus an offset of 8 pixels.
     */
    setupHeroButton() {
        document.querySelectorAll<HTMLElement>('.storytellinghero').forEach((el) => {
            el.insertAdjacentHTML('beforeend', '<button class="strtl-hero-btn-down strtl-animate animate-delay-l" aria-label="Scroll to next section"><span class="icon icon-arrow-down"></span></button >');
        });

        document.querySelectorAll<HTMLElement>('.strtl-hero-btn-down').forEach(el => {
            el.addEventListener('click', (event) => {
                event.preventDefault();

                window.scrollTo({
                    top: (el.closest('.storytellinghero')?.clientHeight || 0) + 8,
                    behavior: 'smooth',
                });
            });
        });
    }

    /**
     * Changes the position of the breadcrumbs in the storytelling page.
     * 
     * This function repositions the breadcrumbs element (with class 'cse-brcr') to be after the
     * first block element (with class 'storytellinghero') if it exists and there is no section menu.
     * Otherwise, it repositions the breadcrumbs element to be after the section menu element.
     * Finally, it adds the class 'show' to the breadcrumbs element and initializes the Breadcrumbs
     * component and sets up a resize event listener to re-initialize the component on window resize.
     */
    changePositionBreadcrumbs() {
        const block = document.querySelector<HTMLElement>('#primarycontent > .block');
        const sectionMenu = document.querySelector<HTMLElement>('.section-menu');
        const cseBrcr = document.querySelectorAll<HTMLElement>('.cse-brcr');

        if (block?.classList.contains('storytellinghero') && !sectionMenu) {
            block.after(cseBrcr[0]);
        } else if(sectionMenu){
            sectionMenu.after(cseBrcr[0]);
        }
        
        cseBrcr.forEach(el => el.classList.add('show'));
    
        Breadcrumbs.init();
        window.onresize = () => {
            Breadcrumbs.init();
        }
    }

    /**
     * Ensures that the page starts from the top when reloaded or navigated back to.
     *
     * This function sets the scroll restoration behavior of the page to manual if supported, 
     * preventing automatic restoration of the scroll position. If not supported, it sets up 
     * a function to scroll to the top of the page before the page is unloaded.
     */
    startFromTop() {
        if (history.scrollRestoration) {
            history.scrollRestoration = 'manual';
        } else {
            window.onbeforeunload = function () {
                window.scrollTo(0, 0);
            };
        }
    }

    /**
     * Removes the loading icon from the page.
     * 
     * This function is called after the page content has been relocated.
     * It adds the class 'show-content' to all elements with the class 'storytelling-container', which
     * hides the loading icon. It also removes the class 'is-fixed' from all elements with the class
     * 'section-menu', which fixes the section menu to the top of the page.
     */
    removeLoadingIcon() {
        document.querySelectorAll<HTMLElement>('.storytelling-container').forEach(el => el.classList.add('show-content'));
        document.querySelectorAll<HTMLElement>('.section-menu').forEach(el => el.classList.remove('is-fixed'));
    }

    /**
     * Relocates the page content to create a more visually appealing layout.
     * 
     * This function relocates the section menu and the available languages block to be after the hero block.
     * If the section menu has no items (i.e., no sections are available), it removes the section menu element.
     * It also adds the class 'show-content' to the storytelling container element, which hides the loading icon.
     * Finally, it removes the class 'is-fixed' from the section menu element, which fixes the section menu to the top of the page.
     */
    relocatePageContent() {
        // index = 0
        const sectionMenu = document.querySelector('.section-menu');
        const heroEl = document.querySelector('.storytellinghero');
        let hideSectionMenu = false;

        if (sectionMenu) {
            const sectionMenuItems = sectionMenu.querySelectorAll(".section-menu__dropdown li");

            if (!sectionMenuItems.length) {
                hideSectionMenu = true;
                sectionMenu.remove();
            }
        }

        if (!heroEl) return;

        // index = 1
        const availableLanguages = document.querySelector('.available-languages');

        if (availableLanguages) {
            heroEl.parentNode?.insertBefore(availableLanguages, heroEl.nextElementSibling);
        }

        if(!hideSectionMenu && sectionMenu) {
            heroEl.parentNode?.insertBefore(sectionMenu, heroEl.nextElementSibling);
        }
    }
}

const storytelling = new Storytelling({
    blockParallaxSelector: '.block[data-orientation][data-speed]',
    enableParallax: true
});

export default Storytelling;
export { storytelling };
