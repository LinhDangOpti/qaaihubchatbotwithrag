export interface ResolvedImageSrc {
    thumbSrc: string;
    fullSrc: string;
}

interface ParsedSrc {
    url: string;
    width: number;
}

function parseSrcset(srcset: string): ParsedSrc[] {
    const result: ParsedSrc[] = [];
    const re = /(\S+)\s+(\d+)w/g;
    let match: RegExpExecArray | null;

    while ((match = re.exec(srcset)) !== null) {
        const width = parseInt(match[2], 10);
        if (!isNaN(width)) {
            result.push({
                url: match[1],
                width
            });
        }
    }

    return result;
}

function getTargetWidth(viewportWidth: number): number {
    if (viewportWidth < 540) return 700;
    if (viewportWidth < 960) return 1200;
    if (viewportWidth < 1200) return 1440;
    if (viewportWidth < 1600) return 1920;
    return 3840;
}

function toAbsoluteUrl(src: string): string {
    return new URL(src, document.baseURI).href;
}

export function resolveImageSrc(
    img: HTMLImageElement,
    viewportWidth: number = window.innerWidth,
    toAbsolute: boolean = false
): ResolvedImageSrc {
    const srcsetAttr = img.getAttribute("data-srcset") || "";
    const baseSrc = img.getAttribute("data-src") || img.getAttribute("src") || "";

    let thumbSrc = baseSrc;
    let fullSrc = baseSrc;

    const parsed = parseSrcset(srcsetAttr);

    if (parsed.length === 0) {
        return { thumbSrc, fullSrc };
    }

    // thumbnail logic
    const w375 = parsed.find(p => p.width === 375);
    thumbSrc = w375
        ? w375.url
        : parsed.reduce((min, cur) =>
              cur.width < min.width ? cur : min
          ).url;

    // full image logic
    const target = getTargetWidth(viewportWidth);
    const bestMatch = parsed.reduce((prev, cur) =>
        Math.abs(cur.width - target) < Math.abs(prev.width - target) ? cur : prev
    );

    fullSrc = bestMatch.url;

    return { thumbSrc, fullSrc };
}