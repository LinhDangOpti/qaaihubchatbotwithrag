import { resolveImageSrc } from "./helpers/resolve-image-src";
import { Assets, Application, Sprite, Texture, Ticker, BLEND_MODES} from "pixi.js";
import HeroVideoHtml5Manager from "./hero-video-html5-manager";

interface QuoteCardOptions {
    imageSrc: string;
    videoSrc?: string;
    spotSize?: number;
}

class QuoteCard {
    private readonly el: HTMLElement;
    private readonly app: Application;

    private readonly bgi?: Sprite;
    private readonly bgv?: Sprite;
    private readonly spotlight: Sprite;
    private readonly spotlightSize: number;

    // motion state
    private tx = 0;
    private ty = 0;
    private cx = 0;
    private cy = 0;

    private sx = 0;
    private sy = 0;
    private spotX = 0;
    private spotY = 0;
    private spotDelay = 0.025;

    // mode
    private isHovering = false;
    private enableIdleMotion = false;

    // idle motion
    private idleVx = 0;
    private idleVy = 0;
    private idleSpeed = 0.15;
    private maxOffsetX = 0;
    private maxOffsetY = 0;
    private resizeScheduled = false;
    private spotOpacityTarget = 0;
    private bgDarkAlphaTarget = 0.6;

    private lastCw = 0;
    private lastCh = 0;
    private lastDpr = Math.max(1, window.devicePixelRatio);

    private resizeObserver?: ResizeObserver;
    private constructor(
        el: HTMLElement,
        app: Application,
        bgi: Sprite | undefined,
        bgv: Sprite | undefined,
        spotlight: Sprite,
        spotlightSize: number = 400
    ) {
        this.el = el;
        this.app = app;
        this.bgi = bgi;
        this.bgv = bgv;
        // this.darkGradient = darkGradient;
        this.spotlight = spotlight;
        this.spotlightSize = spotlightSize;

        this.enableIdleMotion = this.el.classList.contains("idle-motion");

        this.resize();
        window.addEventListener("resize", this.resize);
        
        // Observe element size changes
        if (window.ResizeObserver) {
            this.resizeObserver = new ResizeObserver(() => this.resize());
            this.resizeObserver.observe(this.el);
        }
        
        this.bindEvents();
        
        Ticker.shared.add(this.tick);

        if (this.enableIdleMotion) {
            this.setRandomIdleDirection();
        }

    }

    static async create(el: HTMLElement, options: QuoteCardOptions, forceCanvas: boolean = false): Promise<QuoteCard> {
        const app = new Application();

        await app.init({
            backgroundAlpha: 0,
            antialias: true,
            autoDensity: true,
            resolution: Math.max(1, window.devicePixelRatio),
            autoStart: true,
        });

        el.appendChild(app.canvas);

        // Ensure canvas covers the element
        app.canvas.style.position = 'absolute';
        app.canvas.style.top = '0';
        app.canvas.style.left = '0';
        app.canvas.style.width = '100%';
        app.canvas.style.height = '100%';

        let bgi: Sprite | undefined;
        let bgv: Sprite | undefined;

        // image
        if (options.imageSrc) {
            const imageUrl = options.imageSrc;

            // preload
            await Assets.load(imageUrl);

            // create texture + sprite
            const texture = Texture.from(imageUrl);
            bgi = new Sprite(texture);
            
            bgi.anchor.set(0.5);
            app.stage.addChild(bgi);
        }

        // spotlight on mousemove
        const spotlight = QuoteCard.createSpotlight(
            options.spotSize ?? 750
        );
        app.stage.addChild(spotlight);

        return new QuoteCard(
            el,
            app,
            bgi,
            bgv,
            // darkGradient,
            spotlight,
            options.spotSize ?? 750
        );
    };

    private static createSpotlight(size: number): Sprite {
        const canvas = document.createElement("canvas");
        canvas.width = size;
        canvas.height = size;

        const ctx = canvas.getContext("2d")!;
        const r = size / 2;

        const grad = ctx.createRadialGradient(r, r, 0, r, r, r);
        grad.addColorStop(0, "rgba(173, 120, 130, .6)");
        grad.addColorStop(1, "rgba(173, 120, 130, 0)"); 

        ctx.fillStyle = grad;
        ctx.fillRect(0, 0, size, size);

        const sprite = new Sprite(Texture.from(canvas));
        sprite.anchor.set(0.5);
        sprite.alpha = 0;

        return sprite;
    };

    private bindEvents() {
        this.el.addEventListener("mouseenter", () => {
            this.isHovering = true;
            // this.bgDarkAlphaTarget = 1;
            this.spotOpacityTarget = 1;
        });

        this.el.addEventListener("mousemove", e => {
            this.isHovering = true;
            this.spotOpacityTarget = 1;
            const r = this.el.getBoundingClientRect();
            const mx = (e.clientX - r.left) / r.width - 0.5;
            const my = (e.clientY - r.top) / r.height - 0.5;

            this.tx = mx * r.width * 0.2;
            this.ty = my * r.height * 0.2;

            this.sx = e.clientX - r.left;
            if(this.sx < r.width * 0.3) this.sx = r.width * 0.3;
            if(this.sx > r.width * 0.7) this.sx = r.width * 0.7;
            // this.sy = e.clientY - r.top;
        });

        this.el.addEventListener("mouseleave", e => {
            this.isHovering = false;
            const r = this.el.getBoundingClientRect();
            // this.bgDarkAlphaTarget = 0.6;
            this.spotOpacityTarget = 0;
            if (!this.enableIdleMotion) {
                this.tx = 0;
                this.ty = 0;
            }else{
                this.setRandomIdleDirection();
            }
            this.sx = r.width / 2;
        });
    };

    private setRandomIdleDirection(){
        const angle = Math.random() * Math.PI * 2;
        this.idleVx = Math.cos(angle) * this.idleSpeed;
        this.idleVy = Math.sin(angle) * this.idleSpeed;
    }

    private resize = () => {
        if (this.resizeScheduled) return;
        this.resizeScheduled = true;
        requestAnimationFrame(() => {
            this.resizeScheduled = false;
            this.doResize();
        });
    };

    private doResize = () => {
        const r = this.app.renderer;
        const cw = this.el.offsetWidth;
        const ch = this.el.offsetHeight;

        // VM-safe clamp + stabilization
        const rawDpr = window.devicePixelRatio || 1;
        const dpr = Math.min(2, Math.max(1, Math.round(rawDpr)));

        const dprChanged = dpr !== this.lastDpr;
        const sizeChanged = cw !== this.lastCw || ch !== this.lastCh;

        if (!dprChanged && !sizeChanged) return;

        // VM fix: guard against zero or bogus sizes
        if (cw < 10 || ch < 10) return;

        this.lastDpr = dpr;
        this.lastCw = cw;
        this.lastCh = ch;

        r.resolution = dpr;
        r.resize(cw, ch);

        // VM fix: guard against zero or bogus sizes
        if (dprChanged || sizeChanged) {
            requestAnimationFrame(() => {
                r.resize(this.lastCw, this.lastCh);
            });
        }

        if (dprChanged) {
            this.spotlight.texture.destroy(true);

            const size = this.spotlightSize;
            const canvas = document.createElement("canvas");
            canvas.width = size;
            canvas.height = size;

            const ctx = canvas.getContext("2d")!;
            const r2 = size / 2;
            const grad = ctx.createRadialGradient(r2, r2, 0, r2, r2, r2);
            grad.addColorStop(0, "rgba(173, 120, 130, .5)");
            grad.addColorStop(1, "rgba(173, 120, 130, 0)");

            ctx.fillStyle = grad;
            ctx.fillRect(0, 0, size, size);

            this.spotlight.texture = Texture.from(canvas);
        }

        // check avatar
        const avatar = this.el.querySelector<HTMLImageElement>(".card-qwhb__avt img");

        this.sy = avatar 
            ? avatar.getBoundingClientRect().top - this.el.getBoundingClientRect().top + avatar.getBoundingClientRect().height / 2 
            : ch / 2;

        const target = this.bgi ?? this.bgv;
        if (!target) {
            this.maxOffsetX = 0;
            this.maxOffsetY = 0;
            this.spotlight.position.set(cw / 2, ch / 2);
            if (!this.isHovering) {
                this.sx = cw / 2;
                // this.sy = ch / 2;
            }
            return;
        }

        const tex = target.texture;

        const iw = tex.orig.width;
        const ih = tex.orig.height;

        const scale = Math.max(cw / iw, ch / ih) * 1.2;
        target.scale.set(scale);
        target.position.set(cw / 2, ch / 2);

        if (this.bgi && this.bgv) {
            const other = target === this.bgi ? this.bgv : this.bgi;
            other.scale.set(scale);
            other.position.set(cw / 2, ch / 2);
        }

        const bgWidth = iw * scale;
        const bgHeight = ih * scale;

        this.maxOffsetX = Math.max(0, (bgWidth - cw) / 2);
        this.maxOffsetY = Math.max(0, (bgHeight - ch) / 2);

        // ensure spotlight is centered on resize (important for mobile / touch)
        this.spotlight.position.set(cw / 2, ch / 2);
        if (!this.isHovering) {
            this.sx = cw / 2;
            // this.sy = ch / 2;
        }

        // initialize smoothed spotlight position to avoid jump on resize
        this.spotX = this.sx;
        this.spotY = this.sy;

        // clamp current offset to new max offsets
        this.cx = Math.max(-this.maxOffsetX, Math.min(this.cx, this.maxOffsetX));
        this.cy = Math.max(-this.maxOffsetY, Math.min(this.cy, this.maxOffsetY));
    };

    private tick = () => {
        if(this.enableIdleMotion){
            if (!this.isHovering) {
                this.cx += this.idleVx;
                this.cy += this.idleVy;
                if (this.cx > this.maxOffsetX) {
                    this.cx = this.maxOffsetX;
                    this.idleVx *= -1;
                } else if (this.cx < -this.maxOffsetX) {
                    this.cx = -this.maxOffsetX;
                    this.idleVx *= -1;
                }
                if (this.cy > this.maxOffsetY) {
                    this.cy = this.maxOffsetY;
                    this.idleVy *= -1;
                } else if (this.cy < -this.maxOffsetY) {
                    this.cy = -this.maxOffsetY;
                    this.idleVy *= -1;
                }
            }else if (this.isHovering) {
                this.cx += (this.tx - this.cx) * 0.04;
                this.cy += (this.ty - this.cy) * 0.04;
                this.cx = Math.max(-this.maxOffsetX, Math.min(this.cx, this.maxOffsetX));
                this.cy = Math.max(-this.maxOffsetY, Math.min(this.cy, this.maxOffsetY));
            }
            else {
                this.cx += (0 - this.cx) * 0.04;
                this.cy += (0 - this.cy) * 0.04;
            }
        }

        // use renderer size divided by resolution so coordinates match resize() calculations
        const cw = this.app.renderer.screen.width;
        const ch = this.app.renderer.screen.height;

        const px = cw / 2 + this.cx;
        const py = ch / 2 + this.cy;

        if (this.bgi) this.bgi.position.set(px, py);
        if (this.bgv) this.bgv.position.set(px, py);

        this.spotlight.alpha += (this.spotOpacityTarget - this.spotlight.alpha) * 0.05;

        // smooth spotlight movement toward target mouse/touch position
        this.spotX += (this.sx - this.spotX) * this.spotDelay;
        this.spotY = this.sy;

        this.spotlight.x = this.spotX;
        this.spotlight.y = this.spotY;
    };

    destroy() {
        Ticker.shared.remove(this.tick);
        window.removeEventListener("resize", this.resize);
        this.resizeObserver?.disconnect();
        this.app.destroy(true, { children: true });
    }
}

function isBadGPU(): boolean {
    const canvas = document.createElement("canvas");
    const gl = canvas.getContext("webgl") as WebGLRenderingContext | null
        ?? canvas.getContext("experimental-webgl") as WebGLRenderingContext | null;

    if (!gl) return true;

    const debug = gl.getExtension("WEBGL_debug_renderer_info");
    if (!debug) return true;

    const renderer = gl
        .getParameter(debug.UNMASKED_RENDERER_WEBGL)
        .toLowerCase();

    return (
        renderer.includes("vmware") ||
        renderer.includes("virtualbox") ||
        renderer.includes("swiftshader") ||
        renderer.includes("llvmpipe") ||
        renderer.includes("software") ||
        renderer.includes("basic render")
    );
}

document.querySelectorAll<HTMLElement>(".card-qwhb").forEach(async el => {

    const image = el.querySelector<HTMLImageElement>(".card-qwhb__ibg img");
    const video = el.querySelector<HTMLVideoElement>(".card-qwhb__ibg video");

    const imageSrc = image ? resolveImageSrc(image).fullSrc : '';
    const videoSrc = video ? video.src : '';

    if (!isBadGPU()){
        await QuoteCard.create(el, {imageSrc, videoSrc, spotSize: 750});
    }

    new HeroVideoHtml5Manager({
        element: el.querySelector<HTMLElement>(".qwhb-hero-container"),
        videoSelectors: "video.big-hero-video"
    });
});


export default QuoteCard;
