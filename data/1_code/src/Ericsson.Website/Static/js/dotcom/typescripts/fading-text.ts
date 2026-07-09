interface TextRevealBlock extends HTMLElement {
  _textRevealSpans?: NodeListOf<HTMLSpanElement>;
  _textRevealIndex?: number;
  _scrollBuffer?: number;
  _ro?: ResizeObserver;

  _revealTimer?: number | null;
  _revealGoal?: number;
  _revealDelay?: number;
}

const TextReveal = {
  selector: ".txt-rev",
  _scrollHandler: null as ((e: Event) => void) | null,

  init() {
    document.querySelectorAll<TextRevealBlock>(this.selector).forEach((block) => {
      this.setupBlock(block);

      // attach a resize observer once per block
      if (!block._ro) {
        const ro = new ResizeObserver(() => {
          this.resetBlock(block);
          this.initialPartialReveal(block);
        });
        ro.observe(block);
        block._ro = ro;

        block._textRevealIndex = 0;
        block._scrollBuffer = 0;
        block._revealTimer = null;
        block._revealGoal = 0;
        block._revealDelay = 0;
      }

      // initial partial reveal if already visible
      this.initialPartialReveal(block);
    });

    // console.log('text reveal init');

    this.bindScroll();

    window.addEventListener('pauseMovingElemEvent', this.destroy.bind(this));
    window.addEventListener('startMovingElemEvent', this.init.bind(this));
  },

  destroy() {
    // remove global scroll listener
    if (this._scrollHandler) {
      window.removeEventListener("scroll", this._scrollHandler);
      this._scrollHandler = null;
    }

    // reset on each block
    document.querySelectorAll<TextRevealBlock>(this.selector).forEach((block) => {
      
      // reset timer
      if (block._revealTimer != null) {
        clearInterval(block._revealTimer);
        block._revealTimer = null;
      }

      // disconnect and delete observer
      if (block._ro) {
        block._ro.disconnect();
        delete block._ro;
      }

      // remove all clones
      block.querySelectorAll<HTMLElement>(".txt-rev__fdt").forEach((clone) => clone.remove());

      // restore original (remove sr-only to show)
      const original = block.querySelector<HTMLElement>(".txt-rev__cnt");
      original?.classList.remove("sr-only");
      original?.classList.add("show");

      // clear state
      delete block._textRevealSpans;
      delete block._textRevealIndex;
      delete block._scrollBuffer;
    });
  },

  setupBlock(block: TextRevealBlock) {
    const original = block.querySelector<HTMLElement>(".txt-rev__cnt");
    if (!original) 
      return;

    // clone for fade-in effect: (screen reader mustn't go and read clone element)
    const clone = original.cloneNode(true) as HTMLElement;
    clone.classList.remove("txt-rev__cnt");
    clone.classList.add("txt-rev__fdt");
    clone.setAttribute("role", "presentation");
    clone.setAttribute("aria-hidden", "true");

    // hide original (screen reader still can read)
    original.classList.add("sr-only");

    this.wrapTextPreservingTags(clone);
    block.appendChild(clone);

    const spans = clone.querySelectorAll<HTMLSpanElement>("span.char-rev");
    block._textRevealSpans = spans;
    block._textRevealIndex = 0;
    block._scrollBuffer = 0;
  },

  wrapTextPreservingTags(container: HTMLElement) {
    const walker = document.createTreeWalker(container, NodeFilter.SHOW_TEXT, null);
    const textNodes: Node[] = [];

    while (walker.nextNode()) {
      if (walker.currentNode) textNodes.push(walker.currentNode);
    }

    textNodes.forEach((node) => {
      const parent = node.parentNode;
      if (!parent) return;

      const frag = document.createDocumentFragment();
      node.textContent?.split("").forEach((char) => {
        const span = document.createElement("span");
        span.textContent = char;
        span.classList.add('char-rev');
        frag.appendChild(span);
      });

      parent.replaceChild(frag, node);
    });
  },

  // ------------------------------------------------------------------
  // helpers for initial partial reveal
  positionRatioInViewport(block: HTMLElement): number | null {
    const rect = block.getBoundingClientRect();
    const vh = window.innerHeight;

    if (rect.bottom <= 0 || rect.top >= vh) 
      return null;

    const centerY = rect.top + rect.height / 2;
    const ratio = 1 - (centerY / vh - .25);
    return Math.max(0, Math.min(1, ratio));
  },

  // reveal spans
  revealUpTo(block: TextRevealBlock, targetIndex: number, delay?: number) {
    if (!block._textRevealSpans) return;

    const spans = block._textRevealSpans;
    const total = spans.length;
    const goal = Math.max(0, Math.min(targetIndex, total));
    const current = block._textRevealIndex ?? 0;

    if (typeof delay === "number") block._revealDelay = delay;

    // if target moved backward, snap and stop animator
    if (goal < current) {
      for (let i = 0; i < total; i++) {
        if (i < goal) spans[i].classList.add("revealed");
        else spans[i].classList.remove("revealed");
      }
      block._textRevealIndex = goal;
      block._revealGoal = goal;
      if (block._revealTimer != null) {
        clearInterval(block._revealTimer);
        block._revealTimer = null;
      }
      return;
    }

    // set the goal
    block._revealGoal = goal;

    // start if not running
    if (block._revealTimer == null) {
      block._revealTimer = window.setInterval(() => {
        const idx = block._textRevealIndex ?? 0;
        const g = block._revealGoal ?? 0;

        if (idx >= g) {
          // reached current goal -> stop until goal changes again
          clearInterval(block._revealTimer!);
          block._revealTimer = null;
          return;
        }

        // reveal in order
        spans[idx].classList.add("revealed");
        block._textRevealIndex = idx + 1;
      }, block._revealDelay ?? 0);
    }
  },

  // call on init/resize
  initialPartialReveal(block: TextRevealBlock) {
    if (!block._textRevealSpans) return;

    const ratio = this.positionRatioInViewport(block);
    // console.log(ratio);
    if (ratio === null) 
      return;

    const total = block._textRevealSpans.length || 1;
    const target = Math.floor(total * ratio);

    // const eased = ratio;
    // const targetIndex = Math.floor(total * eased);
    this.revealUpTo(block, target);
  },

  // end helpers
  // -------------------------------------------------------------------------

  bindScroll() {
    if (this._scrollHandler) 
      return;

    //console.log('text is revealing');
    let lastScrollY = window.scrollY;

    this._scrollHandler = () => {
      const currentY = window.scrollY;
      const deltaY = Math.abs(currentY - lastScrollY);

      document.querySelectorAll<TextRevealBlock>(this.selector).forEach((block) => {
        const rect = block.getBoundingClientRect();
        const gap = parseInt(block.dataset.gap ?? "100", 10);
        const height = block.clientHeight || 0;
        const viewportHeight = window.innerHeight;

        const fullyInView = rect.bottom >= gap && rect.top <= viewportHeight - gap;
        if (!fullyInView || !block._textRevealSpans) return;

        const spans = block._textRevealSpans;
        const totalSpans = spans.length || 1;
        const revealStep = (viewportHeight * 0.75 + height * 0.5 - gap) / totalSpans;

        block._scrollBuffer = (block._scrollBuffer ?? 0) + deltaY;

        const revealNext = () => {
          if (
            (block._scrollBuffer ?? 0) >= revealStep &&
            (block._textRevealIndex ?? 0) < totalSpans
          ) {
            spans[block._textRevealIndex!].classList.add("revealed");
            block._textRevealIndex = (block._textRevealIndex ?? 0) + 1;
            block._scrollBuffer = (block._scrollBuffer ?? 0) - revealStep;
            setTimeout(revealNext, 200); // delay between each character
          }
        };

        revealNext();
      });

      lastScrollY = currentY;
    };

    window.addEventListener("scroll", this._scrollHandler, { passive: true });
  },

  resetBlock(block: TextRevealBlock) {
    if (!block._textRevealSpans) return;
    if (block._revealTimer != null) {
      clearInterval(block._revealTimer);
      block._revealTimer = null;
    }
    block._textRevealSpans.forEach(s => s.classList.remove("revealed"));
    block._textRevealIndex = 0;
    block._revealGoal = 0;
    block._scrollBuffer = 0;
  }
};

(function () {
  TextReveal.init();
})();
