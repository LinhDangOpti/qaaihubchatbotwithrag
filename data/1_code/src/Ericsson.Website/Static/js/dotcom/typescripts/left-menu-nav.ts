import LeftMenu from '../../eds-modules/left-menu.js';
import Tree from '../../eds-modules/tree.js';
import DataLayerService from './helpers/dataLayerService';

const leftMenuNav = (() => {
  Tree.init();
  LeftMenu.init();

  const leftMenu = document.getElementById('leftmenu');
  if (!leftMenu) return;

  leftMenu.querySelectorAll('a').forEach((item) => {
    item.addEventListener('click', (e) => {
      if (e.target instanceof HTMLAnchorElement) {
        const parent = getParentMenuItem(item);

        DataLayerService.sendLeftMenuEvent({
          leftmenuItem: item.innerText,
          leftmenuAction: 'Click',
          leftmenuParent: parent,
        });
      }
    });
  });

  leftMenu.querySelectorAll('i').forEach((icon) => {
    icon.addEventListener('click', () => {
      const parent = icon.parentElement;
      const leftMenuAction = parent?.classList.contains('opened') ? 'Collapse' : 'Expand';

      DataLayerService.sendLeftMenuEvent({
        leftmenuItem: parent?.innerText || '',
        leftMenuAction,
        leftmenuParent: 'None',
      });
    });
  });

  function getParentMenuItem(currentItem: Element) {
    const parentLi = currentItem.closest('li');

    if (parentLi) {
      const parentMenuItem = parentLi.querySelector('a');
      return parentMenuItem?.textContent || 'None';
    }

    return 'None';
  }
})();

export default leftMenuNav;
