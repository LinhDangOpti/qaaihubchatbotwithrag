/**
 * This function adjusts the position of certain elements on the page based on the scroll position.
 * It is designed to fix the position of icons when the page is scrolled.
 */
const fixIconsOnScroll = () => {
  const footerContainer = document.querySelector<HTMLElement>('.footer-container');
  const miniFooter = document.querySelector<HTMLElement>('.mini-footer');
  const els = ['.sticky-share-fn', '.avaamo__icon', '.sticky-feedback-fet', '.pause-element', '.facade-chatbot-icon'];
  const ft = footerContainer ? footerContainer : miniFooter;
  const rectFt = ft?.getBoundingClientRect();
  const fot = (rectFt?.top || 0) + window.scrollY;
  const fh = ft?.offsetHeight || 0;
  const wH = Math.max(document.documentElement.clientHeight, window.innerHeight || 0);
  const wW = Math.max(document.documentElement.clientWidth, window.innerWidth || 0);
  const wS = window.scrollY;
  const btm = (wW >= 1200) ? 28 : 16;

  for (const el of els) {
    const item = document.querySelector<HTMLElement>(el);

    if (wS + wH - fot <= 0) {
      item?.setAttribute('style', '');

      continue;
    }

    if (el === '.pause-element') {
      item?.setAttribute('style', 'position:absolute;bottom:' + (fh + btm + 58) + 'px !important');
    } else {
      item?.setAttribute('style', 'position:absolute;bottom:' + (fh + btm) + 'px !important');
    }
  };
};

export { fixIconsOnScroll };