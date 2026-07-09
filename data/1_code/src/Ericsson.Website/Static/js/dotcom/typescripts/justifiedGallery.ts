const ratioCache = new WeakMap<HTMLImageElement, number>();

export interface JustifiedGalleryOptions {
    rowHeight?: number;
    margins?: number;
    lastRow?: "justified" | "nojustify" | "hide" | "center";
    animate?: boolean;
}

export function justifiedGallery(
    container: HTMLElement,
    options: JustifiedGalleryOptions = {}
) {
    const rowHeight = options.rowHeight ?? 180;
    const margins = options.margins ?? 5;
    const lastRow = options.lastRow ?? "nojustify";
    const animate = options.animate ?? true;

    const items = Array.from(
        container.querySelectorAll<HTMLElement>(".egallery-item")
    );

    if (!items.length) return;

    container.style.position = "relative";
    container.classList.add("init");

    let topOffset = 0;

    // Disable animations before layout
    if (animate) {
        items.forEach(i => {
            i.style.transition = "none";
        });
    }

    let row: HTMLElement[] = [];
    let rowWidth = 0;
    const containerWidth = container.clientWidth;

    function getRatio(img: HTMLImageElement) {
        if (ratioCache.has(img)) return ratioCache.get(img)!;
        const r = img.naturalWidth / img.naturalHeight;
        ratioCache.set(img, r);
        return r;
    }

    function flushRow(isLast: boolean) {
        if (row.length === 0) return;

        const totalMargins = margins * (row.length - 1);
        let naturalWidth = 0;

        row.forEach(item => {
            const img = item.querySelector('img')!;
            naturalWidth += getRatio(img) * rowHeight;
        });

        let scale = (containerWidth - totalMargins) / naturalWidth;

        if (isLast && lastRow === "nojustify") scale = 1;
        if (isLast && lastRow === "center") scale = 1;

        let left = 0;

        if (isLast && lastRow === "center") {
            const total = naturalWidth * scale + totalMargins;
            left = (containerWidth - total) / 2;
        }

        row.forEach(item => {
            const img = item.querySelector("img")!;
            const w = getRatio(img) * rowHeight * scale;
            const h = rowHeight * scale;

            item.style.position = "absolute";
            item.style.left = `${left}px`;
            item.style.top = `${topOffset}px`;
            item.style.width = `${w}px`;
            item.style.height = `${h}px`;
            item.style.opacity = '1';

            left += w + margins;
        });

        topOffset += rowHeight * scale + margins;
        row = [];
        rowWidth = 0;
    }

    // Build rows
    items.forEach(item => {
        const img = item.querySelector('img')!;
        const w = getRatio(img) * rowHeight;

        row.push(item);
        rowWidth += w;

        if (rowWidth > containerWidth) {
            flushRow(false);
        }
    });

    flushRow(true);
    container.style.height = `${topOffset}px`;

    // Smooth animation after layout
    if (animate) {
        requestAnimationFrame(() => {
            items.forEach(i => {
                i.style.transition = "all 0.1s ease";
            });
        });
    }

    // Dispatch event just like jQuery version
    const doneEvent = new CustomEvent("complete", { bubbles: true });
    container.dispatchEvent(doneEvent);
}
