import Accordion from '@eds-modules/accordion.js';
import DataLayerService from './dataLayerService';

class FaqHelpers {
    init() {
        Accordion.init();
        this.addEvent();
    }

    /**
     * Trigger Google Tag Manager (GTM) "expandClick" event when user clicks to expand a FAQ item.
     * The event data includes the text of the accordion item title.
     */
    addEvent() {
        const accordionTitleNodes = document.querySelectorAll('.accordion-title');

        accordionTitleNodes.forEach((titleNode) => {
            titleNode.addEventListener('click', () => {
                const isOpen = titleNode.closest('.accordion-item')?.classList.contains('open');

                if (isOpen) {
                    DataLayerService.sendExpandClick({
                        'blockName': titleNode.textContent
                    });
                }
            });
        });
    }
}

export default FaqHelpers;
