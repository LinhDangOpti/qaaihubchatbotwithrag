const Footer = {
  listeners: [],
  init() {
    const [year] = document.getElementsByClassName('footer__copyright-year');
    year.textContent = new Date().getFullYear();
  },

  destroy() {
  },
};

export default Footer;
