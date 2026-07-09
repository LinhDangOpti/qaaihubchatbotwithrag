const Breadcrumbs = {

  init() {
    const breadcrumbs = document.querySelectorAll('.eds-breadcrumb');
    function detach(node) {
      return node.parentElement.removeChild(node);
    }
    breadcrumbs.forEach(function(breadcrumb){
      const b = breadcrumb,
        bWrap = document.body,
        bWidth = b.offsetWidth * 0.95,
        bItems = b.querySelectorAll('.eds-breadcrumb__item:not(.eds-breadcrumb__item--collapsed)'),
        bItemsLength = bItems.length,
        c = b.querySelector('.eds-collapsed-breadcrumb'),
        cToggle = b.querySelector('.eds-breadcrumb__item--collapsed'),
        cDropdown = b.querySelector('.eds-collapsed-breadcrumb__items'),
        cItems = b.querySelectorAll('.eds-collapsed-breadcrumb__items .eds-breadcrumb__item');

      // get sum of widths of items
      let bItemWidths = 0;
      bItems.forEach((item) => { 
        bItemWidths += item.offsetWidth; 
      });

      // reset
      let currentDropdownItems = [];
      cItems.forEach((item) => {
        currentDropdownItems.push(detach(item));
      });

      c.classList.remove('active');
      for(let i = currentDropdownItems.length-1; i>=0; i--){
        c.after(currentDropdownItems[i]);
      }
      cToggle.removeEventListener('click', () => {});
      cDropdown.style.left = 'auto';
      cDropdown.style.right = 'auto';

      // wrap items into dropdown list
      if(bWidth < 380 && bItemWidths > bWidth && bItemsLength > 3){
          c.classList.add('active');
          bItems.forEach((item, i) => {
            if(i >= 1 && i <= bItemsLength - 3) cDropdown.append(detach(item));
          });
      }
      else if(bWidth > 380 && bWidth <= 480 && bItemWidths > bWidth && bItemsLength > 4){
        c.classList.add('active');
        bItems.forEach((item, i) => {
          if(i >= 1 && i <= bItemsLength - 4) cDropdown.append(detach(item));
        });
      }
      else if(bWidth > 480 && bWidth <= 580 && bItemWidths > bWidth && bItemsLength > 5){
        c.classList.add('active');
        bItems.forEach((item, i) => {
          if(i >= 1 && i <= bItemsLength - 5) cDropdown.append(detach(item));
        });
      }
      else if(bWidth > 580 && bWidth <= 760 && bItemWidths > bWidth && bItemsLength > 6){
        c.classList.add('active');
        bItems.forEach((item, i) => {
          if(i >= 1 && i <= bItemsLength - 6) cDropdown.append(detach(item));
        });
      }
      // show up
      b.style.visibility = "visible";

      // dropdown styling 
      if(cDropdown.querySelectorAll('.eds-breadcrumb__item').length){
        const direction = bWrap.classList.contains('rtl') ? 'right' : 'left',
          inset = (-cDropdown.offsetWidth / 2 + 36) > -46 ? (-cDropdown.offsetWidth / 2 + 36) : -48;
        if(direction == 'right') cDropdown.style.right = inset + 'px';
        else cDropdown.style.left = inset + 'px';
      }

      // show dropdown when click to toggle
      cToggle.addEventListener('click', function(e){
        e.preventDefault();
        this.closest('.eds-collapsed-breadcrumb').classList.add('eds-collapsed-breadcrumb--expanded');
      });

      // hide dropdown list when click outside
      window.addEventListener('mouseup', function(e){
        if (!cDropdown.contains(e.target)){
          c.classList.remove('eds-collapsed-breadcrumb--expanded');
        } 
      });
    });
  },
};

export default Breadcrumbs;
