const ShareSocialLink = {
  selector: '.share-fn-item__link',

  initialize: ()=> {
    document.querySelectorAll(ShareSocialLink.selector).forEach((shareEl) => {
      shareEl.addEventListener('click', (e) => {
        e.preventDefault();
        ShareSocialLink.initShareLinkItem(shareEl);
      });
      (shareEl as HTMLElement).addEventListener('keydown', (e: KeyboardEvent) => {
        if (e.key === 'Enter') {
          ShareSocialLink.initShareLinkItem(shareEl);
        }
      });
    });
  },

  initShareLinkItem: (shareEl: Element)=> {
    if (!shareEl) {
      return;
    }
    const templateUrl = shareEl.getAttribute('templateurl');
    if (!templateUrl) {
      return;
    }
    let currentPageUrl = new URL(window.location.href);
    if (shareEl.id == 'Share_Twitter') {
      currentPageUrl.searchParams.set('v', `${Math.round(Date.now() + Math.random() * 1000)}`);
    }
    let socialQuery = shareEl.getAttribute('socialQuery');
    if (socialQuery) {
      const socialQueryDecode = decodeURIComponent(socialQuery);
      currentPageUrl.search = `${currentPageUrl.search}${currentPageUrl.search ? `&` : '?'}${socialQueryDecode}`;
    }

    if (typeof templateUrl === 'string') {
      const currentPageUrlString = currentPageUrl.toString();
      let shareUrl = templateUrl.replace(/{encodeUrl}/g, encodeURIComponent(currentPageUrlString));
      if (shareEl.id == 'Share_Email') {
        window.location.href = shareUrl;
        return;
      }
      window.open(shareUrl, 'popup', 'width=600,height=600');
    } 
  }

};

(function() {
  ShareSocialLink.initialize();
})();