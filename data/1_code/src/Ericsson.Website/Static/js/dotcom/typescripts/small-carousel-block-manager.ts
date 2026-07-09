import SmallCarouselBlockHelpers from "./helpers/small-carousel-block-helpers";

const elements = document.querySelectorAll<HTMLElement>('.small-carousel-block__slider');

elements.forEach(element => {
    const helper = new SmallCarouselBlockHelpers(element);

    helper.init();
});