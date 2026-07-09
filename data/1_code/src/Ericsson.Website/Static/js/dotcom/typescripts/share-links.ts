const ShareLinks = {
  sharelinkcontainerselector: ".js-sharelinks",
  sharelinkitemselector: ".js-sharelink",
  noTouchSelector: "no-touchevents",
  facebookitemselector: "sharelinks-fb",
  facebookGraphUrl: "https://graph.facebook.com",
  links: null as NodeListOf<HTMLAnchorElement> | null,
  pageurl: "",

  addEvents() {
    this.links = document.querySelectorAll<HTMLAnchorElement>(
      `${this.sharelinkcontainerselector} ${this.sharelinkitemselector}`
    );
    const container = document.querySelector<HTMLElement>(this.sharelinkcontainerselector);
    this.pageurl = container?.getAttribute("data-pageurl") || "";

    this.links?.forEach((link) => {
      link.addEventListener("click", (e) => this.onShareLinkClick(e));
      link.addEventListener("keydown", (e) => this.onShareLinkClick(e));
    });
  },

  onShareLinkClick(e: Event) {
    if (
      (e.type === "click" ||
        (e.type === "keydown" && (e instanceof KeyboardEvent && (e.keyCode === 0 || e.keyCode === 13)))) &&
      !(
        document.documentElement.classList.contains(this.noTouchSelector) &&
        e.currentTarget instanceof HTMLElement &&
        (e.currentTarget as HTMLElement).getAttribute("target") === "_blank"
      )
    ) {
      if ((e.currentTarget as HTMLElement).classList?.contains(this.facebookitemselector)) {
        const link = (e.currentTarget as HTMLAnchorElement).getAttribute("href");
        e.preventDefault();
        this.scrapAndReloadFacebookShare(link || "");
      }
    }
  },

  scrapAndReloadFacebookShare(facebookUrl: string) {
    const httpRequest = new XMLHttpRequest();
    httpRequest.open("POST", this.facebookGraphUrl, true);
    httpRequest.onreadystatechange = () => {
      if (httpRequest.readyState === 4) {
        window.open(facebookUrl, "popup", "width=600,height=600");
      }
    };

    let url = window.location.href;
    const ogUrl = document.querySelector<HTMLMetaElement>("meta[property='og:url']");

    if (ogUrl !== null && typeof ogUrl !== 'undefined') {
      const ogUrlValue = ogUrl.getAttribute('content');
      if (ogUrlValue !== null && ogUrlValue !== '') {
        url = ogUrlValue.toString();
      } else {
        console.warn('<meta property="og:url" content=""> is empty. Falling back to window.location');
      }
    } else {
      console.warn('<meta property="og:url" content=""> is missing. Falling back to window.location');
    }

    httpRequest.send(`scrape=true&id=${encodeURIComponent(url)}`);
    return false;
  },
};

(function() {
  ShareLinks.addEvents();
})();