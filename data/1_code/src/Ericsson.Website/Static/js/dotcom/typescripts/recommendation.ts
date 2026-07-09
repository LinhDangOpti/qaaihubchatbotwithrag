import {getCookiePurposeNameByConsentManager} from "./helpers/get-cookie-purpose-names";
import {checkConsentLoaded} from "./helpers/showConsentScreen";
import DataLayerService from "./helpers/dataLayerService";

interface PageTrackingData {
    contentId: number;
    numberOfVisits: number;
    timeSpentSeconds: number;
    scrollPercentage: number;
    lastVisitUtc: Date;
    expiration: number;
    contentTags: number[];
}

const Recommendation = {
    el: document.querySelector<HTMLElement>(".recommendation-content"),
    block: null as HTMLElement | null,
    scrollPercentage: 0 as number,
    delaySeconds: 10 as number,
    dataUrl: "" as string,
    contentId: 0 as number,
    contentTags: [] as number[],
    recommendedItemIds: [] as number[],
    async init() {

        if (!this.el) {
            return;
        }
        const startTime = Date.now();

        try {
            await checkConsentLoaded();
            const purposeName = getCookiePurposeNameByConsentManager();
            const lowerPurposeName = purposeName.map((n) => n.toLowerCase());

            if (purposeName.length === 0 || !lowerPurposeName.includes("functional")) {
                return; // stop init when functional consent is missing
            }
        } catch (err) {
            console.error(err);
            return; // stop init on consent load error
        }

        window.addEventListener("beforeunload", function () {
            const endTime = Date.now();
            const timeSpentSeconds = Math.round((endTime - startTime) / 1000);
            Recommendation.trackPage(timeSpentSeconds)
        });

        window.addEventListener("scroll", () => {
            window.requestAnimationFrame(() => {
                this.scrollPercentage = Recommendation.getScrollPercentage();
            })
        });

        this.dataUrl = "/api/ContentRecommendation/Recommendation";
        this.delaySeconds = parseInt(this.el.dataset.showafterdelay || "10", 10);
        this.contentId = parseInt(this.el.dataset.contentid || "0", 10);
        const tags = this.el.dataset.contenttags || "";
        this.contentTags = tags.split(",").map(tag => parseInt(tag, 10)).filter(tag => !isNaN(tag));
        const canShowPopup = this.el.dataset.canshowpopup || "false";

        if (canShowPopup.toLowerCase() === "true") {
            this.generateBlock();

            this.generateItems().then((ok) => {
                if (ok) {
                    this.setInitialPosition(0.2);
                    if (this.onlyAutoExpandOncePerDay()) {
                        this.showAfterDelay(this.delaySeconds);
                    }
                    this.bindToggle(this.block?.querySelector(".recm-po__tgl") as HTMLElement);
                    this.renderDataCompleted();
                } else this.removeBlock();
            });
        }
    },

    generateBlock() {
        if (!this.el)
            return;

        document.body.insertAdjacentHTML(
            "beforeend",
            `
            <div class="recm-po">
                <div class="recm-po__hdr">
                    <div class="recm-po__tgl">
                        <i class="icon icon-chevron-down"></i>
                        <span>Suggested for you</span>
                    </div>
                </div>
                <div class="recm-po__lst"></div>
            </div>
            `
        );
        this.block = document.body.querySelector(".recm-po");
    },

    async generateItems(): Promise<boolean> {
        if (!this.block) return false;

        const list = this.block.querySelector(".recm-po__lst") as HTMLElement;
        if (!list) return false;

        list.innerHTML = "";

        try {
            let pageTrackingData: PageTrackingData[] = [];
            for (let key in localStorage) {
                if (localStorage.hasOwnProperty(key) && key.startsWith('recommendation:')) {
                    let data: PageTrackingData = JSON.parse(localStorage[key]);
                    const now = Date.now();
                    // If data is expired, remove it from localStorage
                    if (data.expiration < now) {
                        localStorage.removeItem(key);
                    } else {
                        pageTrackingData.push(data);
                    }
                }
            }
            const res = await fetch(this.dataUrl, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                },
                body: JSON.stringify({
                    PageTrackingData: pageTrackingData,
                    CurrentContentId: this.contentId,
                })
            });
            const items = await res.json();
            // Add recommended content ids for further use with data layer push 
            console.log("items:", items);
            console.log("Recommended content ids:", items.data.map(item => item.contentId));
            this.recommendedItemIds = items.data.map(item => item.contentId);

            if (!Array.isArray(items.data)) {
                console.error("Recommendation JSON format invalid:", items);
                return false;
            }

            if (items.data.length === 0) {
                console.error("Recommendation list is empty");
                return false;
            }

            for (const item of items.data) {
                list.insertAdjacentHTML(
                    "beforeend",
                    `
                    <div class="recm-item">
                        <a href="${item.url}" class="recm-item__row">
                            <div class="recm-item__img">${item.imageMarkup}</div>
                            <div class="recm-item__cnt">
                                <div class="recm-item__tle">${item.title}</div>
                                <div class="recm-item__des">${item?.description ?? ''}</div>
                            </div>
                        </a>
                    </div>
                    `
                );
            }
            return true;
        } catch (err) {
            console.error("Recommendation JSON fetch failed:", err);
            return false;
        }
    },

    setInitialPosition(seconds: number) {
        const footer = document.querySelector(".footer-container") as HTMLElement;
        setTimeout(() => {
            this.block?.classList.add("inited");
            if (footer) footer.style.paddingBottom = "40px";
        }, seconds * 1000);
    },

    showBlock() {
        if (!this.block?.classList.contains("show")) {
            this.block?.classList.add("show");
        }
        DataLayerService.sendRecommendedContentShown({recommendedcontentID : this.recommendedItemIds});
    },

    hideBlock() {
        this.block?.classList.remove("show");
    },

    toggleVisibility() {
        if (this.block?.classList.contains("show")) {
            this.hideBlock();
        } else {
            this.showBlock();
        }
    },

    removeBlock() {
        this.block?.remove();
        this.block = null;
    },

    showAtScroll(percentage: number) {
        if (!this.el) return;

        const percent = Math.min(Math.max(percentage, 0), 100) || 50;
        const threshold = percent / 100;

        let triggered = false;

        const onScroll = () => {
            if (triggered || !this.block)
                return;

            const scrollTop = window.scrollY;
            const docHeight = document.documentElement.scrollHeight - window.innerHeight;

            if (docHeight <= 0) return;

            const progress = scrollTop / docHeight;

            if (progress >= threshold) {
                triggered = true;
                window.removeEventListener("scroll", onScroll);

                this.showBlock();
            }
        };

        window.addEventListener("scroll", onScroll);
    },

    showAfterDelay(seconds: number) {
        if (!this.block) return;

        setTimeout(() => {
            this.showBlock();
        }, Math.max(0, seconds * 1000));
    },

    bindToggle(element: HTMLElement) {
        element.addEventListener("click", (e) => {
            this.toggleVisibility();
        });
    },

    getToday(): string {
        return new Date().toISOString().slice(0, 10);
    },

    generatePageKey(): string {
        return `recommendation-on-page-${location.pathname}`;
    },

    hasExpandedToday(): boolean {
        const key = this.generatePageKey();
        return localStorage.getItem(key) === this.getToday();
    },

    markExpandedToday(): void {
        const key = this.generatePageKey();
        localStorage.setItem(key, this.getToday());
    },

    onlyAutoExpandOncePerDay(): boolean {
        if (this.hasExpandedToday()) {
            return false;
        }
        this.markExpandedToday();
        return true;
    },

    getScrollPercentage() {
        const scrollTop = window.scrollY || document.documentElement.scrollTop;
        const windowHeight = document.documentElement.clientHeight;
        const docHeight = document.documentElement.scrollHeight;

        return (scrollTop / (docHeight - windowHeight)) * 100;
    },

    trackPage(timeSpentSeconds) {
        const key = `recommendation:${this.contentId}`;
        const nowUtc = new Date().toISOString();
        const expiryTime = Date.now() + 180 * 24 * 60 * 60 * 1000; // 180 days from now

        // Try to get existing data
        let data = localStorage.getItem(key);
        let tracking;

        if (!data) {
            // Create new tracking record
            tracking = {
                ContentId: this.contentId,
                NumberOfVisits: 1,
                TimeSpentSeconds: timeSpentSeconds,
                LastVisitUtc: nowUtc,
                Expiration: expiryTime,
                ScrollPercentage: this.scrollPercentage,
                ContentTags: this.contentTags
            };
        } else {
            // Update existing record
            tracking = JSON.parse(data);
            tracking.NumberOfVisits += 1;
            tracking.TimeSpentSeconds += timeSpentSeconds;
            tracking.LastVisitUtc = nowUtc;
            tracking.Expiration = expiryTime;
            tracking.ScrollPercentage = this.scrollPercentage;
        }

        // Save back to localStorage
        localStorage.setItem(key, JSON.stringify(tracking));

        return tracking;
    },

    renderDataCompleted() {
        const recommendationList = document.querySelector(".recm-po__lst");
        if (!recommendationList) return;
        recommendationList.querySelectorAll<HTMLAnchorElement>('a').forEach((anchor) => {
            const title = anchor.querySelector<HTMLElement>('.recm-item__tle')?.innerText;
            anchor.addEventListener('click', () => {
                DataLayerService.sendRecommendedContentClick({
                    recommendedcontentName: title,
                    recommendedcontentURL: anchor.href,
                });
            });
        });
    }
};

(function () {
    Recommendation.init();
})();
