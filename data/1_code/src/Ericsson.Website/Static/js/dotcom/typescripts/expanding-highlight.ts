const ExpandingHighlight = {
    MIN_WIDTH: 1200 as number,
    initialized: false as boolean,
    rootRO: null as ResizeObserver | null, // ResizeObserver

    init(): void {
        if (this.initialized) return;
        this.initialized = true;

        this.setupRow();
    },

    setupRow(): void {
        document.querySelectorAll<HTMLElement>('.exp-hl-row').forEach(row => {
            const items: HTMLElement[] = Array.from(row.querySelectorAll<HTMLElement>('.exp-hl-item'));

            // create 
            items.forEach(item => {
                if (!item.querySelector<HTMLElement>('.exp-hl-item__prv')) {
                    const cnt = item.querySelector<HTMLElement>('.exp-hl-item__cnt');
                    if (cnt) {
                        const prv = document.createElement('div');
                        prv.className = 'exp-hl-item__prv';
                        prv.setAttribute('role','presentation');
                        prv.setAttribute('aria-hidden','true');
                        prv.innerHTML = `
                            <div class="exp-hl-item__tle">${cnt.querySelector<HTMLElement>('.exp-hl-item__tle')?.innerHTML || ''}</div>
                            <div class="exp-hl-item__sub">${cnt.querySelector<HTMLElement>('.exp-hl-item__sub')?.innerHTML || ''}</div>
                            `;
                        item.querySelector<HTMLElement>('.exp-hl-item__wrp')!.insertBefore(prv, cnt);
                    }
                }
            });

            // add aria & tabindex
            items.forEach(item => {
                const toggle = item.querySelector<HTMLElement>('.exp-hl-item__tgl')!;
                item.setAttribute('aria-expanded', 'false');
                toggle.setAttribute('tabindex', '0');
            });

            // add row classes and initial active item
            const count = items.length;
            row.classList.add(`has-${count}`);

            // if row doesn’t have active-X class, set the first item as active
            if (!Array.from(row.classList).some(c => c.startsWith('active-'))) {
                row.classList.add('active-1');
            }
            const activeClass = Array.from(row.classList).find(c => c.startsWith('active-'));
            if(activeClass){
                const activeItem = parseInt(activeClass.split('-')[1] || '1', 10) - 1;
                this.activateItem(row, items, activeItem);
            }

            // toggle active item
            items.forEach((item, idx) => {
                const toggle = item.querySelector<HTMLElement>('.exp-hl-item__tgl');
                if (!toggle) return;

                // mouse
                toggle.addEventListener('click', () => {
                    this.activateItem(row, items, idx);
                });

                // keyboard
                toggle.addEventListener('keydown', (ev: KeyboardEvent) => {
                    const k = ev.key;
                    if (k === 'Enter' || k === ' ' || k === 'Spacebar') {
                        ev.preventDefault();
                        this.activateItem(row, items, idx);
                    }
                });
            });
        });
    },

    destroy(): void {
        if (!this.initialized) return;
        this.initialized = false;

        document.querySelectorAll<HTMLElement>('.exp-hl-row').forEach(row => {
            const items = row.querySelectorAll<HTMLElement>('.exp-hl-item');
            items.forEach(item => {
                item.removeAttribute('tabindex');
                item.removeAttribute('aria-expanded');
                item.querySelectorAll<HTMLElement>('.exp-hl-item__prv').forEach(prv => prv.remove());
                item.querySelectorAll<HTMLAnchorElement>('a').forEach(a => a.setAttribute('tabindex','0'));
                item.querySelector<HTMLElement>('.exp-hl-item__tgl')?.removeAttribute('tabindex');
            });
            // row.classList.forEach(c => {
            //     if (c.startsWith('has-') || c.startsWith('active-')) row.classList.remove(c);
            // });
        });
    },

    updateRow(): void {
        document.querySelectorAll<HTMLElement>('.exp-hl-row').forEach(row => {
            const rect = row.getBoundingClientRect();

            const rowWidth = Math.round(rect.width / 3) * 3;
            const rowHeight = rowWidth <= 1410 ? rowWidth / 2 : 705;

            row.style.setProperty('--row-width', `${rowWidth}px`);
            row.style.setProperty('--row-height', `${rowHeight}px`);
        });
    },

    activateItem(row: HTMLElement, items: HTMLElement[], index: number): void {
        Array.from(row.classList)
            .filter(c => c.startsWith('active-'))
            .forEach(c => row.classList.remove(c));

        // reset all
        items.forEach((item) => {
            item.setAttribute('aria-expanded', 'false');

            const toggle = item.querySelector<HTMLElement>('.exp-hl-item__tgl');
            if (toggle) toggle.tabIndex = 0;

            item.querySelectorAll<HTMLAnchorElement>('a').forEach(a => (a.tabIndex = -1));
        });

        // set new active
        row.classList.add(`active-${index + 1}`);

        const activeItem = items[index];
        activeItem.setAttribute('aria-expanded', 'true');

        const activeToggle = activeItem.querySelector<HTMLElement>('.exp-hl-item__tgl');
        if (activeToggle) activeToggle.tabIndex = -1;

        activeItem.querySelectorAll<HTMLAnchorElement>('a').forEach(a => (a.tabIndex = 0));
    },

    checkResize(): void {
        if (window.innerWidth >= this.MIN_WIDTH) {
            this.init();
        } else {
            this.destroy();
        }
    },

    startResizeObserver(): void {
        if (this.rootRO) return;
        this.rootRO = new ResizeObserver(() => {
            this.updateRow();
            this.checkResize();
        });
        this.rootRO.observe(document.documentElement);
    },

    stopResizeObserver(): void {
        if (!this.rootRO) return;
        this.rootRO.disconnect();
        this.rootRO = null;
    }
};

(function () {
    ExpandingHighlight.updateRow();
    ExpandingHighlight.checkResize();
    ExpandingHighlight.startResizeObserver();
})();
