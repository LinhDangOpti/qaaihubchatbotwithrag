import Swiper from "swiper";
import { Navigation, Pagination, Autoplay, A11y, Keyboard } from 'swiper/modules';
import { duplicateItemIfNotEnoughSlides, getBlockData, setSlidesClone } from "./carousel-helpers";
import LoopEnhancePlugin from "./swiper-loop-enhance-plugin";

class SmallCarouselBlockHelpers {
  swiperEl: HTMLElement;
  blockData?: {
    name?: string;
  };
  isSentDataLayerShowEvent?: boolean;
  swipeDrag?: boolean;
  dotClick?: boolean;
  arrowClick?: boolean;
  slidesClone?: HTMLElement[];

  constructor(element: HTMLElement) {
    this.swiperEl = element;
  }

  init() {
    this.blockData = getBlockData(this.swiperEl);
    this.slidesClone = setSlidesClone(this.swiperEl, {
      cloneNode: "true"
    });
    this.initSwiper();
    this.setDocumentWidth();
  }

  setDocumentWidth() {
    document.documentElement.style.setProperty("--document-width", `${document.body.clientWidth}px`);
  }

  initSwiper() {
    const wrapper = this.swiperEl.closest<HTMLElement>(".small-carousel-block");

    duplicateItemIfNotEnoughSlides(this.swiperEl);

    const swiper = new Swiper(this.swiperEl, {
      slidesPerView: "auto",
      spaceBetween: 16,
      centeredSlides: true,
      loop: true,
      speed: 500,
      modules: [Navigation, Pagination, Autoplay, A11y, Keyboard, LoopEnhancePlugin],
      slideToClickedSlide: true,
      loopEnhancePlugin: {
        enableTrackingViewPort: true,
      },
      breakpoints: {
        1200: {
          spaceBetween: 32,
        },
      },
      navigation: {
        nextEl: wrapper?.querySelector<HTMLElement>(".swiper-button-next"),
        prevEl: wrapper?.querySelector<HTMLElement>(".swiper-button-prev"),
      },
      pagination: {
        el: wrapper?.querySelector<HTMLElement>(".swiper-pagination"),
        clickable: false,
      },
      autoplay: {
        delay: 5000,
        disableOnInteraction: false,
      },
      on: {
        init: this.handleSwiperInit.bind(this),
      },
    });

    swiper.on("autoplay", this.handleSwiperAutoplayEvent.bind(this));

    // slideChangeTransitionStart event
    swiper.on("slideChangeTransitionStart", this.handleSwiperSlideChangeTransitionStart.bind(this));

    // slideChangeTransitionEnd event
    swiper.on("slideChangeTransitionEnd", this.handleSwiperSlideChangeTransitionEnd.bind(this));

    // visibleChange event
    swiper.on("visibleChange", this.handleSwiperVisibleChange.bind(this));

    // autoplay time left event
    swiper.on("autoplayTimeLeft", this.handleSwiperAutoplayTimeLeftEvent.bind(this));

    // resize event
    swiper.on("resize", this.handleSwiperResizeEvent.bind(this));
  }

  handleSwiperResizeEvent(swiper: Swiper) {
    this.setDocumentWidth();
    this.setImageHeight(swiper);
  }

  handleSwiperAutoplayTimeLeftEvent(swiper: Swiper, timeLeft: number, percentage: number) {
    const wrapper = this.swiperEl.closest<HTMLElement>(".carousel-container");
    const roundedPercentage = Number(percentage.toFixed(4));

    wrapper?.style.setProperty("--autoplay-percentage-left", `${roundedPercentage * 100}%`);
  }

  handleSwiperSlideChangeTransitionStart(swiper: Swiper) {
    this.removeAllowInteractive(swiper);
  }

  removeAllowInteractive(swiper: Swiper) { 
    swiper.slides.forEach((slide) => {
      slide.classList.remove("allow-interactive");
    });
  }

  handleSwiperSlideChangeTransitionEnd(swiper: Swiper) {
    this.allowInteractive(swiper);
  }

  allowInteractive(swiper: Swiper) {
    const activeSlide = swiper.slides[swiper.activeIndex];

    if (!activeSlide) {
      return;
    }

    activeSlide.classList.add("allow-interactive");
  }

  handleSwiperAutoplayEvent(swiper: Swiper) {
    const wrapper = this.swiperEl.closest<HTMLElement>(".carousel-container");

    const bulletActive = wrapper?.querySelector<HTMLElement>(
      ".swiper-pagination-bullet-active"
    );

    if (bulletActive) {
      bulletActive.classList.add("no-time-left");
    }
  }

  handleSwiperInit(swiper: Swiper) {
    this.setImageHeight(swiper);
    this.allowInteractive(swiper);
  }

  setImageHeight(swiper: Swiper) {
    const wrapper = swiper.el.closest<HTMLElement>(".carousel-container");
    const image = this.swiperEl.querySelector<HTMLElement>(".small-carousel-block__img");

    wrapper?.style.setProperty("--image-height", `${image?.offsetHeight}px`);
  }

  handleSwiperVisibleChange(swiper: Swiper, isVisible: boolean) {
    const wrapper = swiper.el.closest<HTMLElement>(".carousel-container");
    const isPaused = wrapper?.classList.contains("paused");

    if (isVisible) {
      // don't run animation if the carousel is paused is already paused
      if (!isPaused) {
        swiper.autoplay.start();
        this.runPaginationAnimation(swiper);
      }
    } else {
      swiper.autoplay.stop();

      // stop pagination animation if the carousel is paused
      if (isPaused) {
        this.stopPaginationAnimation(swiper);
      }
    }
  }

  runPaginationAnimation(swiper: Swiper) {
    const wrapper = swiper.el.closest(".carousel-container");
    const pagination =
      wrapper?.querySelector<HTMLElement>(".swiper-pagination");

    pagination?.classList.add("animate");
  }

  stopPaginationAnimation(swiper: Swiper) {
    const wrapper = swiper.el.closest(".carousel-container");
    const pagination =
      wrapper?.querySelector<HTMLElement>(".swiper-pagination");

    pagination?.classList.remove("animate");
  }
}

export default SmallCarouselBlockHelpers;
