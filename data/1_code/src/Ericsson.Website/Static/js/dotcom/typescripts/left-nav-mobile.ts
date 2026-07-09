const LeftNavMobile = {
  isShow: true,

  registerListeners: () => {
    document.querySelectorAll<HTMLInputElement>('input[type=radio][name=leftNavigationMobileDropDown]').forEach(item => {
      item.addEventListener('change', function () {
        if (item.value !== '') {
          window.location.href = item.value;
        }
      });
    });

    document.querySelectorAll<HTMLElement>(".leftnav1-mobile .select-box__icon").forEach(item => {
      item.addEventListener("click", () => {
        LeftNavMobile.isShow = !LeftNavMobile.isShow;
        if (LeftNavMobile.isShow) {
          document.querySelectorAll<HTMLInputElement>(".select-box__current").forEach(child => {
            child.blur();
          });
        }
      });
    });
  },
};

window.addEventListener('load', () => {
  LeftNavMobile.registerListeners();
});

