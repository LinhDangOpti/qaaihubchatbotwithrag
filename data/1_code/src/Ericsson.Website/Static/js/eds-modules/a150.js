// import { DotLottie } from '@lottiefiles/dotlottie-web';

const A150 = {

  instances: new Map(),

  getInstance(el) {
    return this.instances.get(el);
  },

  init() {
    const wrappers = document.querySelectorAll('.a150-logotype');
    wrappers.forEach(w => this.initOne(w));
  },

  async initOne(wrapper) {
    const canvas = wrapper.querySelector('canvas');
    const img = wrapper.querySelector('img');

    // const lottieUrl = canvas?.dataset.lottie;
    const gifUrl = img?.dataset.gif;
    const pngUrl = img?.dataset.png;

    if (img) img.classList.remove('show');
    if (canvas) canvas.classList.remove('show');

    // try lottie
    // if (lottieUrl) {
    //   try {
    //     const buffer = await this.fetchLottieBuffer(lottieUrl);
    //     this.startLottie(canvas, buffer);
    //     if (img) img.classList.remove('show');
    //     return;
    //   } catch (err) {
    //     console.warn('A150: Lottie failed, fallback →', err);
    //   }
    // }

    // gif fallback
    if (gifUrl) {
      if (img) {
        img.src = gifUrl;
        img.classList.add('show');
      }
      if (canvas) canvas.classList.remove('show');
      return;
    }

    // png fallback
    if (pngUrl) {
      if (img) {
        img.src = pngUrl;
        img.classList.add('show');
      }
      if (canvas) canvas.classList.remove('show');
      return;
    }

  },

  // gif restart
	
	restartGif(el) {
		const clone = el.cloneNode(true);
		el.replaceWith(clone);
		return clone;
	},
	startGif(el) {
		if (el.dataset.gif) {
			el.src = el.dataset.gif;
		}
		el = this.restartGif(el);
	},
	stopGif(el) {
		el.src = el.dataset.png;
	},
	blankGif(el) {
		el.src = '';
	},

	// lottie controls

  // async fetchLottieBuffer(url) {
  //   const res = await fetch(url);
  //   if (!res.ok) throw new Error('HTTP ' + res.status);
  //   return res.arrayBuffer();
  // },

  // startLottie(canvas, buffer) {
  //   if (!canvas) return;

  //   canvas.classList.add('show');

  //   const instance = new DotLottie({
  //     canvas,
  //     autoplay: true,
  //     loop: true,
  //     data: buffer,
  //     renderConfig: {
  //       autoResize: true,
  //       devicePixelRatio: window.devicePixelRatio || 1
  //     }
  //   });

  //   this.instances.set(canvas, instance);
  // },

  // startAnimation(el) {
  //   const i = this.instances.get(el);
  //   if (i && i.play) i.play();
  // },

  // pauseAnimation(el) {
  //   const i = this.instances.get(el);
  //   if (i && i.pause) i.pause();
  // },

  // stopAnimation(el) {
  //   const i = this.instances.get(el);
  //   if (i && i.stop) i.stop();
  // }
};

export default A150;

