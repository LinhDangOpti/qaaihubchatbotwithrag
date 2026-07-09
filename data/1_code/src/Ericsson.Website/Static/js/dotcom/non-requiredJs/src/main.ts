/*
manager	things that take care of themselves
service	things that transform data / talk to webapis
helper	helps other functions making life easier
handler	handles plugins
*/
export enum BREAKPOINT {
    SM = 480,
    MD = 768,
    LG = 1200,
}

"use strict";

import {pillGlitchActiveMode} from "../../typescripts/helpers/chart-helpers";
import {addRequireConfig} from "../../typescripts/helpers/add-require-config";
import {isValidSelector} from "../../typescripts/helpers/is-valid-selector";
import {legacyBannerPosition} from "../../typescripts/helpers/legacy-banner-position";
import {optionalComponents} from "../../typescripts/helpers/load-optional-components";
import {marketoLoadForm} from "../../typescripts/helpers/marketo-load-form";
import {scrollToHashtag} from "../../typescripts/helpers/scroll-to-hashtag";

window.cbResDebounceDelay = 100;
window.cbResTimeout = 0;
window.cbAcceptEventSet = 0;
window.optimizedLoadForPoorDevice = () => {
    return window.innerWidth < BREAKPOINT.MD;
};

const hash = document.querySelector('[name="e.buildversion"]')?.getAttribute('content') || Math.random().toString(36).substring(2, 15);

addRequireConfig();

// @ts-ignore
import(/* webpackIgnore: true */ `./main-es-module.js?v=${hash}`).catch(() => {});

// {moduleName:'', moduleSelector :'', moduleHandler : ()=>{}, isLoaded: false}
window.lazyLoadModules = {};

window["uibasepath"] = '/static/';
optionalComponents();

// glitch active mode in pills chart
pillGlitchActiveMode();

const etrvHero = document.querySelectorAll<HTMLElement>('.etrv-hero');
const cseBrcr = document.querySelectorAll<HTMLElement>('.cse-brcr');

if (etrvHero.length && cseBrcr.length) {
    etrvHero.forEach(item => {
        item.after(cseBrcr[0]);
    });

    cseBrcr.forEach(item => {
        item.classList.add('show');
    });

    requirejs(["breadcrumbs"], function (Breadcrumbs) {
        Breadcrumbs.default.init();
    });
}

const etrsHero = document.querySelectorAll<HTMLElement>('.etrs-hero');

if (etrsHero.length && cseBrcr.length) {
    etrsHero.forEach(item => {
        item.after(cseBrcr[0]);
    });

    cseBrcr.forEach(item => {
        item.classList.add('show');
    });

    requirejs(["breadcrumbs"], function (Breadcrumbs) {
        Breadcrumbs.default.init();
    });
}

if (window.location.hash && isValidSelector(window.location.hash)) {
    const hashEl = document.querySelector<HTMLElement>(window.location.hash);

    if (hashEl) {
        const originScrollRestoration = history.scrollRestoration;

        if (originScrollRestoration && originScrollRestoration !== 'manual') {
            // browser automatically scroll to previous position after refresh a page so we need to disable it temporary.
            history.scrollRestoration = 'manual';
        }

        if (document.querySelectorAll<HTMLElement>(".section-menu").length) {
            document.addEventListener('SECTIONMENU_LOADED', () => scrollToHashtag());
        } else {
            scrollToHashtag();
        }
    }
}

// old browser warning posstion on Marketing landing page
if (document.querySelectorAll<HTMLElement>(".marketing-landing-header").length > 0) {
    legacyBannerPosition();

    window.addEventListener('scroll', () => {
        legacyBannerPosition();
    });
}

const mktoFormLead = document.querySelectorAll<HTMLElement>(".mktoFormLead");

if (mktoFormLead.length) {
    const config: {
        formIds: string[];
    } = {
        formIds: [],
    };

    mktoFormLead.forEach(item => {
        const id = item.getAttribute('data-formid');

        if (id && !config.formIds.includes(id)) {
            config.formIds.push(id);
        }
    });

    marketoLoadForm(config);
}

document.querySelectorAll('.no-divider-border').forEach((el: Element) => {
    const parentDiv = el.closest('div.dividerblock');
    if (parentDiv) {
        (parentDiv as HTMLElement).style.margin = '0';
    }
});


const promoBlocks = document.querySelectorAll('.promo-block');
promoBlocks.forEach((block) => {
    const linkElement = block.querySelector('a');

    if (!linkElement) return;

    linkElement.addEventListener('click', () => {
        const promoName = block.querySelector('.promo-block__tle')?.textContent?.trim() || '';
        const promoItem = linkElement.textContent?.trim() || '';
        const promoLink = (linkElement as HTMLAnchorElement).href;

        const dataLayerObject = {
            event: 'promoNavigation',
            promoName: promoName,
            promoItem: promoItem,
            promoLink: promoLink,
        };

        (window as any).dataLayer = (window as any).dataLayer || [];
        (window as any).dataLayer.push(dataLayerObject);
    });
});

const disabledWatermarkIcon = document.body.classList.contains("disabled-watermark-icon");
if (disabledWatermarkIcon) {
	console.debug('disabled watermark icon on UI');
	window.initAiWatermarkIcon = () => {};
	window.debounceInitAiWatermarkIcon = () => {};
} else {
	console.debug('enable watermark icon on UI');
	function initAiWatermarkIcon(container?: HTMLElement) {
		const aiImagesEl = document.querySelectorAll<HTMLElement>(
			'img[data-ai-generated=true]:not([data-watermark-loaded])',
		);
		const watermarkWrapperClass = 'ai-watermark-wrapper';
		aiImagesEl.forEach((aiImageEl) => {
			let moveElement = aiImageEl;
			// only move image tag
			const parentIsPictureTag =
				aiImageEl.parentElement?.tagName?.toLocaleLowerCase() == 'picture';

			if (parentIsPictureTag) {
				moveElement = aiImageEl.parentElement;
			}
			// mark as renderred
			aiImageEl.setAttribute('data-watermark-loaded', 'true');
			const wrapper = document.createElement('div');
			wrapper.style.position = 'relative';
			wrapper.className = watermarkWrapperClass;
			wrapper.setAttribute('data-ai-watermark-wrapper', 'true');
            const imageTypeName = aiImageEl.dataset.imageTypeName;
            if(imageTypeName){
                wrapper.setAttribute('data-image-type-name', imageTypeName);
            }
			moveElement.parentNode?.insertBefore(wrapper, moveElement);
			wrapper.appendChild(moveElement);
		});
	}
	initAiWatermarkIcon();

	window.initAiWatermarkIcon = initAiWatermarkIcon;
	let debounceId;
	window.debounceInitAiWatermarkIcon = (container, delayTime = 500) => {
		if (debounceId) {
			clearTimeout(debounceId);
		}
		debounceId = setTimeout(() => {
			window.initAiWatermarkIcon();
		}, delayTime);
	};
}
