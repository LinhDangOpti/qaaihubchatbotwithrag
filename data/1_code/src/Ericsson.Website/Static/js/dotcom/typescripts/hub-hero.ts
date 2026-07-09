import { Application, Sprite, Texture, Ticker} from "pixi.js";

interface HeroSpotlightOptions {
    spotRadius?: number;
    rayHeight?: number;
    raySpeed?: number;
    spotSpeed?: number;
}

interface Metrics {
    titleWidth: number;
    cx: number;
    cy: number;
    rayWidth: number;
    rayMoveLimit: number;
    initialX: number;
}

class HeroSpotlight {
    private readonly hero: HTMLElement;
    private readonly layer: HTMLElement;
    private readonly title: HTMLElement;
    private readonly content?: HTMLElement;

    private readonly app: Application;

    private spotlight!: Sprite;
    private ray!: Sprite;

    private metrics!: Metrics;

    // constants
    private readonly SPOT_RADIUS: number;
    private readonly RAY_HEIGHT: number;
    private readonly RAY_SPEED: number;
    private readonly SPOT_SPEED: number;
    private readonly SCALE_SPEED: number;
    private readonly isCentered: boolean;
    private readonly isMobile: boolean;

    // motion state
    private rayX = 0;
    private spotX = 0;
    private targetX = 0;

    private rayScale = 1;
    private targetRayScale = .75;

    private rayOpacity = .5;
    private targetRayOpacity = .5;

    private spotScale = 1;
    private targetSpotScale = 0.6;

    private spotOpacity = 0.75;
    private targetSpotOpacity = 0.75;

    // resize
    private resizeObserver?: ResizeObserver;
    private resizeScheduled = false;

    constructor(
        hero: HTMLElement,
        options: HeroSpotlightOptions = {}
    ) {
        const layer = hero.querySelector<HTMLElement>(".mwc-hero__anm");
        const title = hero.querySelector<HTMLElement>("h1");
        const content = hero.querySelector<HTMLElement>(".mwc-hero__cnt");

        if (!layer || !title) {
            throw new Error("HeroSpotlight: missing required elements");
        }

        this.hero = hero;
        this.layer = layer;
        this.title = title;
        this.content = content ?? undefined;
        this.isCentered = hero.classList.contains("align--center");
        this.isMobile = window.innerWidth < 768;

        this.SPOT_RADIUS = options.spotRadius ?? 325;
        this.RAY_HEIGHT = options.rayHeight ?? 4;
        this.RAY_SPEED = options.raySpeed ?? 0.01;
        this.SPOT_SPEED = options.spotSpeed ?? 0.02;
        this.SCALE_SPEED = options.spotSpeed ?? 0.02;

        this.app = new Application();

        void this.init();
    }

    // INIT
    private async init() {
        await this.app.init({
            resizeTo: this.layer,
            backgroundAlpha: 0,
            antialias: true,
            autoDensity: true,
        });

        this.layer.appendChild(this.app.canvas);
        Object.assign(this.app.canvas.style, {
            position: "absolute",
            inset: "0",
        });

        this.app.stage.eventMode = "static";
        this.app.stage.hitArea = this.app.screen;

        this.metrics = this.getMetrics();

        this.createSprites();
        this.bindPointerEvents();
        this.setupResizeObserver();

        Ticker.shared.add(this.tick);

        this.hero.classList.add("effect--loaded");
    }

    // METRICS
    private getMetrics(): Metrics {
        const layerR = this.layer.getBoundingClientRect();
        const titleR = this.title.getBoundingClientRect();
        const titleWidth = 400;
        
        return {
            titleWidth,
            cx: this.isCentered
                ? layerR.left + layerR.width / 2
                : layerR.left + layerR.width / 2 - titleWidth / 4,
            cy: layerR.height / 2,
            rayWidth: titleWidth,
            rayMoveLimit: titleWidth / 2,
            initialX: layerR.left + layerR.width / 2
        };
    }

    // TEXTURES
    private radialTexture(radius: number): Texture {
        const size = radius * 2;
        const c = document.createElement("canvas");
        c.width = c.height = size;

        const ctx = c.getContext("2d")!;
        const g = ctx.createRadialGradient(
            radius, radius, 0,
            radius, radius, radius
        );

        g.addColorStop(0, "rgba(237, 178, 110, 0.5)");
        g.addColorStop(1, "rgba(237, 178, 110, 0)");

        ctx.fillStyle = g;
        ctx.fillRect(0, 0, size, size);

        return Texture.from(c);
    }

    private horizontalRadialTexture(width: number, height: number): Texture {
        const c = document.createElement("canvas");
        c.width = width;
        c.height = height;

        const ctx = c.getContext("2d")!;
        const g = ctx.createRadialGradient(
            c.width / 2, c.height / 2, 0,
            c.width / 2, c.height / 2, c.width / 2
        );

        g.addColorStop(0, "rgba(255, 238, 218, 0.9)");
        g.addColorStop(1, "rgba(255, 238, 218, 0)");

        ctx.fillStyle = g;
        ctx.fillRect(0, 0, c.width, c.height);

        return Texture.from(c);
    }

    // SPRITES
    private createSprites() {
        const spotTexture = this.radialTexture(this.SPOT_RADIUS);
        const rayTexture = this.horizontalRadialTexture(this.metrics.rayWidth, this.RAY_HEIGHT);

        this.spotlight = new Sprite(spotTexture);
        this.spotlight.anchor.set(0.5);
        this.spotlight.blendMode = "add";

        this.ray = new Sprite(rayTexture);
        this.ray.anchor.set(0.5);
        this.ray.blendMode = "add";

        this.app.stage.addChild(this.spotlight, this.ray);

        this.rayX = this.metrics.initialX;
        this.spotX = this.metrics.initialX;
        this.targetX = this.metrics.initialX;
    }

    private bindPointerEvents() {
        this.app.stage.on("pointermove", e => {
            const offset = e.global.x - this.metrics.cx;
            const max = this.metrics.rayMoveLimit;

            this.targetX = !this.isMobile 
                ? this.metrics.cx + Math.max(-max, Math.min(max, offset)) 
                : this.metrics.cx;

            this.targetSpotScale = !this.isMobile ? 1 : 0.5;
            this.targetSpotOpacity = 1;
            this.targetRayScale = !this.isMobile ? 1 : 0.5;
            this.targetRayOpacity = 1;
        });

        this.app.stage.on("pointerout", () => {
            this.targetX = this.metrics.initialX;
            this.targetSpotScale = !this.isMobile ? 0.6 : 0.4;
            this.targetSpotOpacity = !this.isMobile ? 0.75 : 0.5;
            this.targetRayScale = !this.isMobile ? 0.75 : 0.5;
            this.targetRayOpacity = !this.isMobile ? 0.5 : 0.5;
        });
    }

    // RESIZE
    private setupResizeObserver() {
        const checkResize = () => {
            this.metrics = this.getMetrics();

            this.app.stage.hitArea = this.app.screen;

            this.ray.texture.destroy(true);
            this.ray.texture = this.horizontalRadialTexture(
                this.metrics.rayWidth,
                this.RAY_HEIGHT
            );

            this.rayX = this.spotX = this.targetX = this.metrics.initialX;
        };

        this.resizeObserver = new ResizeObserver(() => {
            if (this.resizeScheduled) return;
            this.resizeScheduled = true;

            requestAnimationFrame(() => {
                this.resizeScheduled = false;
                checkResize();
            });
        });

        this.resizeObserver.observe(this.layer);
        this.resizeObserver.observe(this.title);
    }

    // TICK
    private tick = () => {
        this.rayX += (this.targetX - this.rayX) * this.RAY_SPEED;
        this.rayScale += (this.targetRayScale - this.rayScale) * this.SCALE_SPEED;
        this.spotX += (this.targetX - this.spotX) * this.SPOT_SPEED;
        this.spotScale += (this.targetSpotScale - this.spotScale) * this.SCALE_SPEED;

        this.spotlight.position.set(this.spotX, this.metrics.cy);
        this.spotlight.scale.set(this.spotScale);
        this.spotOpacity += (this.targetSpotOpacity - this.spotOpacity) * this.SCALE_SPEED;
        this.spotlight.alpha = this.spotOpacity;

        this.ray.position.set(this.rayX, this.metrics.cy);
        this.ray.scale.set(this.rayScale);
        this.rayOpacity += (this.targetRayOpacity - this.rayOpacity) * this.SCALE_SPEED;
        this.ray.alpha = this.rayOpacity;
    };

    // DESTROY
    destroy() {
        Ticker.shared.remove(this.tick);
        this.resizeObserver?.disconnect();
        this.app.destroy(true, { children: true });
    }
}

// export default HeroSpotlight;

document.querySelectorAll<HTMLElement>(".mwc-hero.effect--enable").forEach(el => {
    new HeroSpotlight(el);
});
