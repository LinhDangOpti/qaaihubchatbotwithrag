/**
 * Manage gif image for pause and play
 * You can use this object to control gif image through cloudflare CDN
 */
const gifImageManager = {
  init() {
    // pause event
    window.addEventListener('pauseMovingElemEvent', this.pauseHandler.bind(this));

    // start event
    window.addEventListener('startMovingElemEvent', this.startHandler.bind(this));
  },
  pauseHandler() {
    // call image in event to catch all image
    const images = document.querySelectorAll<HTMLImageElement>('[data-gif-image="True"]');

    // use [].forEch for performance instead of for-of or for-in
    [].forEach.call(images, (image: HTMLImageElement) => {
      const staticImageSrc = image.dataset.staticImageSrc;
      const originSrc = image.dataset.originSrc;
      const originSrcset = image.dataset.originSrcset;
      const originLazySrc = image.dataset.originLazySrc;

      // save origin srcset
      !originSrcset && image.setAttribute('data-origin-srcset', image.srcset || image.dataset.srcset || "");

      // replace in srcSet
      if(image.srcset) {
        image.srcset = this.getPauseUrl(image.srcset);
      } else if(image.dataset.srcset) {
        image.dataset.srcset = this.getPauseUrl(image.dataset.srcset);
      }

      // replace src in origin image
      if(image.classList.contains('lazyload')) {
        !originSrc && image.setAttribute('data-origin-src', image.dataset.src || image.src);

        image.src = this.getPauseUrl(image.dataset.src || '') || this.getPauseUrl(image.src);
      } else {
        !originSrc && image.setAttribute('data-origin-src', image.src);

        image.src = this.getPauseUrl(image.src);
      }

      // save origin data-src
      if(image.dataset.src) {
        !originLazySrc && image.setAttribute('data-origin-lazy-src', image.dataset.src);

        image.dataset.src = this.getPauseUrl(image.dataset.src);
      }

      // replace src in case 'no-CDN'
      if(staticImageSrc) {
        image.src = staticImageSrc;
      }

      // replace src in source element
      const sources = image.parentElement?.querySelectorAll<HTMLSourceElement>('source');

      // use [].forEch for performance instead of for-of or for-in
      [].forEach.call(sources, (source: HTMLSourceElement) => {
        // save source srcset
        const sourceOriginSrcset = source.dataset.originSrcset;

        // save source data-src
        const sourceOriginLazySrc = source.dataset.originLazySrc;
        
        !sourceOriginSrcset && source.setAttribute('data-origin-srcset', source.srcset);

        // replace source src set
        source.srcset = this.getPauseUrl(source.srcset);

        // replace in source src lazy load
        if(source.dataset.src) {
          !sourceOriginLazySrc && source.setAttribute('data-origin-lazy-src', source.dataset.src);

          source.dataset.src = this.getPauseUrl(source.dataset.src);
        }
      })
    });
  },
  startHandler() {
    // call image in event to catch all image
    const images = document.querySelectorAll<HTMLImageElement>('[data-gif-image="True"]');

    // use [].forEch for performance instead of for-of or for-in
    [].forEach.call(images, (image: HTMLImageElement) => {
      const originSrc = image.dataset.originSrc;
      const originSrcset = image.dataset.originSrcset;
      const originLazySrc = image.dataset.originLazySrc;

      if(originSrc) {
        image.src = originSrc;
      }

      if(originSrcset) {
        image.srcset = originSrcset;
      }

      if(originLazySrc) {
        image.dataset.src = originLazySrc;
      }

      // replace src in source element
      const sources = image.parentElement?.querySelectorAll<HTMLSourceElement>('source');

      // use [].forEch for performance instead of for-of or for-in
      [].forEach.call(sources, (source: HTMLSourceElement) => {
        const sourceOriginSrcset = source.dataset.originSrcset;
        const sourceOriginLazySrc = source.dataset.originLazySrc;

        if(sourceOriginSrcset) {
          source.srcset = sourceOriginSrcset;
        }

        if(sourceOriginLazySrc) {
          source.dataset.src = sourceOriginLazySrc;
        }
      });
    });
  },
  getPauseUrl(oldUrl: string) {
    oldUrl = oldUrl.replace(window.location.origin, '');

    return oldUrl.split('w,').map(url => {
      url = url.trim();

      // replace dynamic url with static url
      if(url.includes('cdn-cgi/image/format=auto')) {
        return url.replace(/cdn-cgi\/image\/format=auto/g, 'cdn-cgi/image/format=auto,anim=false');
      }
  
      // add cdn url for static assets
      if(url.split('/')[2] === 'assets') {
        return '/cdn-cgi/image/format=auto,anim=false' + url;
      }
  
      // ignore if the url belong to other site or base64 or something like that
      if(url.startsWith('http://') || url.startsWith('https://') || url.startsWith('//') || !url.startsWith('/')) {
        return url;
      }
    }).join('w,');
  }
};

gifImageManager.init();
