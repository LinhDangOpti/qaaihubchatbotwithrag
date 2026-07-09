import Select from '@eds-modules/select';
import DataLayerService from './helpers/dataLayerService';

class SimpleHeroBlock {
  constructor() {
    this.init();
  }

  init() {
    const selectMatchSimpleHero = document.querySelector<HTMLElement>('#selectMatchSimpleHero');
    const matchDropdown = selectMatchSimpleHero && new Select(selectMatchSimpleHero);
  
    matchDropdown?.init();
    matchDropdown?.dom.select.addEventListener('selectOption', () => {
      const selectedValue = matchDropdown.selectedOptions[0];
  
      if(selectedValue) {
        DataLayerService.sendHeroNavigationEvent({
          heroQuicklink: selectedValue,
        });

        if (selectedValue !== "ishighlight") {
          setTimeout(() => {
            window.location.href = selectedValue;
          });
        }
      }
    });
  }
};

const simpleHeroBlock = new SimpleHeroBlock();

export default SimpleHeroBlock;
export { simpleHeroBlock };
