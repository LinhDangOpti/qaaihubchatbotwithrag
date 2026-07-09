import { Swiper } from "swiper/types";
import { currentViewport, DEVICES } from "./breakpoint";

const NUMBER_SLIDE_DESKTOP = 3;

declare module "swiper/types" {
  interface Swiper {
    loopFix: (options: { direction: "next" | "prev"; activeSlideIndex: number; slideTo: boolean }) => void;
  }
}

const trackElementIsInViewPort = (
  element: HTMLElement,
  onChange: (isVisible: boolean) => void,
  options: IntersectionObserverInit = {}
) => {
  const io = new IntersectionObserver(
    ([entry]) => {
      const isVisible = entry.isIntersecting;

      onChange(isVisible);
    },
    { root: null, threshold: [0, 1], rootMargin: '60px 0px 0px -60px', ...options }
  );

  io.observe(element);

  return () => io.disconnect();
};

const getIndexOf = (child: HTMLElement, list: HTMLElement[]) => {
  return list.indexOf(child);
};

const addBulletClickEvent = (
  swiper: Swiper,
  paginationEl: HTMLElement,
  slidesClone: HTMLElement[]
) => {
  const bulletSpan = paginationEl.querySelectorAll<HTMLElement>(
    `.swiper-pagination-bullet`
  );

  bulletSpan.forEach((span, index) => {
    if(index > slidesClone.length - 1) {
      span.parentElement?.removeChild(span);
      return;
    }

    if (span.dataset.attachedEvent === "true") {
      return;
    }

    span.dataset.attachedEvent = "true";

    span.addEventListener(
      "click",
      handleBulletClick.bind(null, swiper, index, slidesClone)
    );
  });
};

const handleBulletClick = (
  swiper: Swiper,
  navRealIndex: number,
  slidesClone: HTMLElement[],
  event: Event
) => {
  event.preventDefault();

  swiper.loopFix({
    direction: "next",
    activeSlideIndex: swiper.activeIndex,
    slideTo: true,
  });

  const navSlide = swiper.slidesEl.querySelector<HTMLElement>(
    `[data-swiper-slide-index="${navRealIndex}"]`
  );

  if (!navSlide || swiper.realIndex === navRealIndex) {
    return;
  }

  // get nav slide index in swiper.slides
  const navSlideIndex = getIndexOf(navSlide, swiper.slides);

  if (navSlideIndex > swiper.activeIndex) {
    moveNextSlide(swiper, navSlide, navSlideIndex, slidesClone);
  } else {
    movePreviousSlide(swiper, navSlide, navSlideIndex, slidesClone);
  }
};

const moveNextSlide = (
  swiper: Swiper,
  navSlide: HTMLElement,
  navSlideIndex: number,
  slidesClone: HTMLElement[]
) => {
  if (swiper.slides[swiper.slides.length - 1] === navSlide) {
    // duplicate first slide and add it to the end of swiper.slidesEl
    const firstSlideIndex = swiper.slides[0].dataset.swiperSlideIndex;
    const firstSlideClone = slidesClone[firstSlideIndex || 0] as HTMLElement;

    // fix image clone not loaded
    const realFirstSlide = swiper.el.querySelector<HTMLElement>(`[data-swiper-slide-index="${firstSlideIndex}"]`);
    const realImage = realFirstSlide?.querySelector<HTMLImageElement>('img.lazyloaded');
    const cloneImage = firstSlideClone?.querySelector<HTMLImageElement>('img');

    // replace image clone with real clone image
    if(realImage && cloneImage && !cloneImage.classList.contains('lazyloaded')) {
      cloneImage.parentElement?.replaceChild(realImage.cloneNode(true) as HTMLElement, cloneImage);
    }

    swiper.slidesEl.appendChild(firstSlideClone);

    // update swiper
    swiper.update();
  }

  // slide to correct item
  window.requestAnimationFrame(() => {
    swiper.slideTo(navSlideIndex);
  });
};

const movePreviousSlide = (
  swiper: Swiper,
  navSlide: HTMLElement,
  navSlideIndex: number,
  slidesClone: HTMLElement[]
) => {
  if (swiper.slides[0] === navSlide) {
    // save current active slide
    const currentActiveSlide = swiper.slides[swiper.activeIndex];

    // item move
    const numberItemMove = Math.ceil(
      swiper.slides.length - 1 - swiper.activeIndex - 1.5
    );
    const numberItemNeedDuplicate = Math.max(
      numberItemMove + swiper.activeIndex + 1 - swiper.slides.length + 1,
      2 - numberItemMove,
      0
    );

    // move number last item to beginning of swiper.slidesEl depends on numberItemMove
    for (let i = 0; i < numberItemMove; i++) {
      swiper.slidesEl.prepend(swiper.slides[swiper.slides.length - 1 - i]);
    }

    // duplicate last item and add it to the beginning of swiper.slidesEl depends on numberItemNeedDuplicate
    const lastSlideIndex =
      swiper.slides[swiper.slides.length - 1].dataset.swiperSlideIndex;
    const lastSlideClone = lastSlideIndex && slidesClone[lastSlideIndex];

    for (let i = 0; i < numberItemNeedDuplicate; i++) {
      swiper.slidesEl.prepend(lastSlideClone);
    }

    // update swiper
    swiper.update();

    // fix loop by reorder the items, revert to active item
    swiper.loopFix({
      direction: "next",
      activeSlideIndex: getIndexOf(currentActiveSlide, swiper.slides),
      slideTo: true,
    });

    // go to correct item
    window.requestAnimationFrame(() => {
      swiper.slideTo(getIndexOf(navSlide, swiper.slides));
    });
  } else {
    // slide to item
    window.requestAnimationFrame(() => {
      swiper.slideTo(navSlideIndex);
    });
  }
};

const removeCloneSlides = (swiper: Swiper) => {
  const activeSlide = swiper.slides[swiper.activeIndex];
  const cloneSlides = swiper.slidesEl.querySelectorAll<HTMLElement>(
    `[data-clone-node="true"]`
  );

  if(!cloneSlides.length) {
    return;
  }

  cloneSlides.forEach((cloneSlide) => {
    swiper.slidesEl.removeChild(cloneSlide);
  });

  // update swiper
  swiper.update();

  // fix loop to correct position
  const currentSlideIndex = swiper.slides.indexOf(activeSlide);

  swiper.loopFix({
    direction: "next",
    activeSlideIndex: currentSlideIndex,
    slideTo: true,
  });

  // loopFix trigger beforeTransitionStart event that pause autoplay so let allow autoplay resume if it is not paused manually
  resumeAutoplay(swiper);
};

const setSlidesClone = (swiperEl: HTMLElement, datasetObject: Record<string, string> = {}) => {
  const slides = Array.from(
    swiperEl.querySelectorAll<HTMLElement>(".swiper-slide")
  );

  return slides.map((slide) => {
    const clone = slide.cloneNode(true) as HTMLElement;
    Object.entries(datasetObject).forEach(([key, value]) => {
      clone.dataset[key] = value;
    });
    clone.classList.remove("hidden");

    // reset image lazyloading
    const imageLazyLoading = clone.querySelector<HTMLElement>(".lazyloading");

    if (imageLazyLoading) {
      imageLazyLoading.classList.remove("lazyloading");
      imageLazyLoading.classList.add('lazyload');
      imageLazyLoading.innerHTML = '';
    }

    return clone;
  });
};

const getBlockData = (swiperEl: HTMLElement) => {
  const blockEl = swiperEl.closest<HTMLElement>('.block');
    
  return {
    name: blockEl?.dataset.blockName || blockEl?.dataset.contentName || swiperEl.dataset.blockName,
  };
}

const getTileData = (slide: HTMLElement) => {
  const dateElement = slide.querySelector<HTMLElement>(
    `[data-event-date="true"]`
  );
  const data: {
    heading?: string;
    description?: string;
    date?: string;
  } = {
    heading: slide.querySelector<HTMLElement>(
      `[data-event-title="true"]`
    )?.innerText,
    description: slide.querySelector<HTMLElement>(
      `[data-event-description="true"]`
    )?.innerText,
  }

  if(dateElement) {
    data.date = dateElement.innerText;
  }

  return data;
};

const resumeAutoplay = (swiper: Swiper) => {
  const wrapperPausedElement = swiper.el.closest<HTMLElement>(".paused");

  if (!wrapperPausedElement) {
    swiper.autoplay.resume();
  }
}

const duplicateItemIfNotEnoughSlides = (swiperEl: HTMLElement) => {
  if(currentViewport() !== DEVICES.DESKTOP) {
    return;
  }

  const slides = swiperEl.querySelectorAll<HTMLElement>(".swiper-slide");

  if(slides.length > NUMBER_SLIDE_DESKTOP) {
    return;
  }

  const newSlidesClone = setSlidesClone(swiperEl, {
    duplicate: "true"
  });
  const slidesEl = swiperEl.querySelector<HTMLElement>(".swiper-wrapper");

  slidesEl?.append(...newSlidesClone);
}

export {
  trackElementIsInViewPort,
  addBulletClickEvent,
  removeCloneSlides,
  setSlidesClone,
  getBlockData,
  getTileData,
  resumeAutoplay,
  NUMBER_SLIDE_DESKTOP,
  duplicateItemIfNotEnoughSlides
};
