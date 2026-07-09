import { triggerAjax, updateLinks } from "@dotcom/typescripts/mycommunitites-feed-manager";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";

const feedUrl = "/api/portal/communitiesFeed";
const contentAreaSelector = ".feed-data";
const selfAreaSelector = ".communities-feed";
const seeAllButtonSelector = ".see-all";
const noResultSelector = ".no-result";

describe("my-community-feed-manager", () => {
    beforeEach(() => {
        window.ssoConfiguration = {
            clientId: 'clientId',
            authority: 'authority',
            redirectUri: 'redirectUri',
            scopes: [],
            tenantId: 'tenantId'
        }
        // Set up a mock DOM
        document.body.innerHTML = `
          <div class="communities-feed"><div class="no-result hidden"></div><div class="no-result hidden"></div><div class="feed-data"></div><div class="see-all"><a href="{0}"></a></div></div>
        `;

        // Mock the global fetch function to avoid real network calls
        global.fetch = vi.fn().mockResolvedValue({
            json: () => Promise.resolve({}),
        });
    });

    afterEach(() => {
        // Restore mocks after each test
        vi.restoreAllMocks();
    });

    it("triggerAjax should be call fetch correctly", async () => {
        triggerAjax();
        expect(fetch).toHaveBeenCalledWith(feedUrl, { headers: {} });
    });

    it("triggerAjax should be handle empty response", async () => {
        await triggerAjax();

        const mainArea = document.querySelector<HTMLElement>(selfAreaSelector);
        const noResultArea =
            mainArea?.querySelectorAll<HTMLElement>(noResultSelector);
        const fullClassname = Array.from(noResultArea || [])
            .map((item) => item.className)
            .join(" ");

        expect(fullClassname).not.toContain("hidden");
    });

    it("triggerAjax should be handle data response", async () => {
        // Mock fetch response
        (global.fetch as any).mockResolvedValueOnce({
            json: () =>
                Promise.resolve({
                    Result: true,
                    Data: {
                        Sites: ["test"],
                    },
                }),
        });

        await triggerAjax();

        const mainArea = document.querySelector<HTMLElement>(selfAreaSelector);
        const contentPlaceholder =
            mainArea?.querySelector<HTMLElement>(contentAreaSelector);
        const seeAllButton =
            mainArea?.querySelector<HTMLElement>(seeAllButtonSelector);

        expect(contentPlaceholder?.innerHTML).not.toBeNull();
        expect(seeAllButton?.classList).not.toContain("hidden");
    });

    it("updateLinks should be process correctly", () => {
        updateLinks('123');

        const mainArea = document.querySelector<HTMLElement>(selfAreaSelector);
        const seeAllButton = mainArea?.querySelector<HTMLElement>(seeAllButtonSelector);
        const linkTag = seeAllButton?.querySelector<HTMLAnchorElement>("a");

        expect(linkTag?.href).toContain('123');
    });
});
