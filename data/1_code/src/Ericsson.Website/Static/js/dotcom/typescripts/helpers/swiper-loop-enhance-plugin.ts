import { Swiper, SwiperModule } from "swiper/types";
import {
  addBulletClickEvent,
  getBlockData,
  getTileData,
  NUMBER_SLIDE_DESKTOP,
  removeCloneSlides,
  setSlidesClone,
  trackElementIsInViewPort,
} from "./carousel-helpers";
import DataLayerService from "./dataLayerService";

type SwiperModuleOptions = Parameters<SwiperModule>[0];

declare module "swiper/types" {
  interface SwiperOptions {
    loopEnhancePlugin?: {
      enableTrackingViewPort: boolean;
    };
  }

  interface SwiperEvents {
    visibleChange: (swiper: Swiper, isVisible: boolean) => void;
  }

  interface Swiper {
    slidesClone?: HTMLElement[];
    isSentDataLayerShowEvent?: boolean;
  }
}

const processInitEvent = (options: SwiperModuleOptions) => {
  const { swiper } = options;

  if (swiper.params.loopEnhancePlugin?.enableTrackingViewPort) {
    trackElementIsInViewPort(
      swiper.el,
      processVisibleChange.bind(undefined, options)
    );
  }

  listenCustomAutoplayEvent(swiper);
  handleDuplicateItems(swiper);
  hideLoadingAnimation(swiper);
};

const processVisibleChange = (
  options: SwiperModuleOptions,
  isVisible: boolean
) => {
  const { swiper, emit } = options;

  emit("visibleChange", isVisible);

  if (isVisible) {
    sentDataLayerShowEvent(swiper);
  }
};

const sentDataLayerShowEvent = (swiper: Swiper) => {
  if (swiper.isSentDataLayerShowEvent) {
    return;
  }

  const slideActive = swiper.slides[swiper.activeIndex];
  const tileData = getTileData(slideActive);
  const blockData = getBlockData(swiper.el);

  const isSmallCarousel = swiper.el.closest(".small-carousel-block");
  const isCarouselHero = swiper.el.closest(".carousel-hero-block-container");
  const isCarouselBlock = swiper.el.closest(".carousel-block-container");

  if (isSmallCarousel) {
    DataLayerService.sendSmallCarouselShownEvent({
      carouselName: blockData?.name,
      carouselItem: tileData.heading || tileData.description || tileData.date,
    });

    swiper.isSentDataLayerShowEvent = true;
  } else if (isCarouselHero) {
    DataLayerService.sendCarouselHeroShownEvent({
      carouselheroName: blockData.name,
      carouselheroItem: tileData.heading || tileData.description,
    });

    swiper.isSentDataLayerShowEvent = true;
  } else if (isCarouselBlock) {
    DataLayerService.sendCarouselShownEvent({
      carouselName: blockData.name,
      carouselItem: tileData.heading || tileData.description,
    });
  }
};

const listenCustomAutoplayEvent = (swiper: Swiper) => {
  const wrapper = swiper.el.closest<HTMLElement>(".carousel-container");

  // pause event
  window.addEventListener("pauseMovingElemEvent", () => {
    swiper.autoplay.stop();
    wrapper?.classList.add("paused");
  });

  // start event
  window.addEventListener("startMovingElemEvent", () => {
    swiper.autoplay.start();
    wrapper?.classList.remove("paused");
  });
};

const processBeforeInitEvent = (options: SwiperModuleOptions) => {
  const { swiper } = options;

  showAllSlides(swiper);

  swiper.slidesClone = setSlidesClone(swiper.el, {
    cloneNode: "true"
  });
};

const showAllSlides = (swiper: Swiper) => {
  const items = swiper.el.querySelectorAll<HTMLElement>(".swiper-slide.hidden");

  items.forEach((item) => {
    item.classList.remove("hidden");
  });
};

const hideLoadingAnimation = (swiper: Swiper) => {
  const wrapper = swiper.el.closest(".carousel-container");
  wrapper
    ?.querySelector<HTMLElement>(".carousel-loading")
    ?.classList.add("hidden");
};

const handleSwiperPaginationRender = (
  options: SwiperModuleOptions,
  swiper: Swiper,
  paginationEl: HTMLElement
) => {
  swiper.slidesClone &&
    addBulletClickEvent(swiper, paginationEl, swiper.slidesClone);
};

const handleSwiperSlideChangeTransitionEnd = (options: SwiperModuleOptions) => {
  const { swiper } = options;

  removeCloneSlides(swiper);
};

const handleSwiperClickEvent = (
  options: SwiperModuleOptions,
  swiper: Swiper,
  event: MouseEvent | TouchEvent | PointerEvent
) => {
  const target = event.target as HTMLElement;
  const anchor = target.closest<HTMLElement>("a:not(.open-readmore)");
  const button = target.closest<HTMLElement>("button:not(.open-readmore)");

  if (!anchor || !button) {
    return;
  }

  const slideClicked =
    anchor.closest<HTMLElement>(".swiper-slide") ||
    button.closest<HTMLElement>(".swiper-slide");

  if (!slideClicked) {
    return;
  }

  const tileData = getTileData(slideClicked);
  const blockData = getBlockData(swiper.el);

  const isSmallCarousel = target.closest(".small-carousel-block");
  const isCarouselHero = target.closest(".carousel-hero-block-container");
  const isCarouselBlock = target.closest(".carousel-block-container");

  if (isSmallCarousel) {
    DataLayerService.sendSmallCarouselClickEvent({
      carouselName: blockData?.name,
      carouselItem: tileData.heading || tileData.description,
    });
  } else if (isCarouselHero) {
    DataLayerService.sendCarouselHeroClickEvent({
      carouselheroName: blockData.name,
      carouselheroItem: tileData.heading || tileData.description,
    });
  } else if (isCarouselBlock) {
    DataLayerService.sendCarouselClickEvent({
      carouselName: blockData.name,
      carouselItem: tileData.heading || tileData.description,
    });
  }
};

const handleSwiperSlideChangeTransitionStart = (options: SwiperModuleOptions) => {
  const { swiper } = options;

  handleDuplicateItems(swiper);
}

const handleDuplicateItems = (swiper: Swiper) => {
  const slidesDuplicate = swiper.el.querySelector<HTMLElement>("[data-duplicate='true']");

  if(!slidesDuplicate) {
    return;
  }

  const slideActive = swiper.slides[swiper.activeIndex];
  const isDuplicateSlideActive = slideActive.dataset.duplicate === "true";

  swiper?.pagination?.bullets?.forEach((bullet, bulletIndex) => {
    bullet.classList.remove("hidden");

    if(isDuplicateSlideActive !== (bulletIndex >= NUMBER_SLIDE_DESKTOP)) {
      bullet.classList.add("hidden");
    }
  });
}

const LoopEnhancePlugin: SwiperModule = (options: SwiperModuleOptions) => {
  const { extendParams, on } = options;

  extendParams({
    loopEnhancePlugin: {
      enableTrackingViewPort: false,
    },
  });

  on("init", processInitEvent.bind(undefined, options));
  on("beforeInit", processBeforeInitEvent.bind(undefined, options));
  on("paginationRender", handleSwiperPaginationRender.bind(undefined, options));
  on(
    "slideChangeTransitionEnd",
    handleSwiperSlideChangeTransitionEnd.bind(undefined, options)
  );
  on("click", handleSwiperClickEvent.bind(undefined, options));
  on("slideChangeTransitionStart", handleSwiperSlideChangeTransitionStart.bind(undefined, options));
};

export default LoopEnhancePlugin;
