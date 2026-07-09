import Accordion from '../../eds-modules/accordion.js';
import DataLayerService from './helpers/dataLayerService';

(() => {
  Accordion.init();

  document.querySelectorAll('.accordion-title').forEach((title) => {
    title.addEventListener('click', () => {
      const isOpen = title.closest('.accordion-item')?.classList.contains('open');
      if (isOpen) {
        DataLayerService.sendExpandClick({
          'blockName': title.textContent,
        });
      }
    });
  });
})();
