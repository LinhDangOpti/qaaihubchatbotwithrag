import DataLayerService from "./helpers/dataLayerService";

(() => {
  const expandableBlocks = document.querySelectorAll('.expandableblock-section');
  expandableBlocks.forEach(function(block) {
    let blockItem = block.querySelector<HTMLButtonElement>(".expandableblock-section-headline");
    blockItem?.addEventListener("click", function(e) {
      let targetElement = e.target as HTMLElement;      
      let parentBlock = targetElement.closest(".expandableblock-section");
      const title = parentBlock?.querySelector(".expandableblock-section-headline");
      const content = parentBlock?.querySelector(".expandableblock-section-content");

      if(title && content && content.classList.contains('is-visible')) {
        const headlineTextElement = title.querySelector(".expandableblock-section-headline__text");
        if (headlineTextElement) {
          const headlineText = headlineTextElement.textContent;

          DataLayerService.sendExpandClick({
            'blockName': headlineText,
          });
        }
      }
    });
    blockItem?.addEventListener('keydown', (event: KeyboardEvent) => {
      if (event.code === 'Space') {
        event.preventDefault();
      }
    });
  });
})();
