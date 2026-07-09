import TabsManagerHelpers from "@dotcom/typescripts/helpers/tabs-manager-helper";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";

describe("tabs-manager", () => {
    let instance: TabsManagerHelpers;

    beforeEach(() => {
      document.body.innerHTML = `
        <div class="product-custom-tabs">
            <div class="tabs" id="tabs">
                <span class="tab tab-title" data-tab="tab--tab-1"> Tab 1 </span>
                <span class="tab tab-title" data-tab="tab--tab-2"> Tab 2  </span>
            </div>
            <div class="tabscontent row">
                <div class="tab-body content xs-12" id="tab--tab-1">
                </div>
                <div class="tab-body content xs-12" id="tab--tab-2">
                </div>
            </div>
        </div>
      `;

      instance = new TabsManagerHelpers({ tabsContainerSelector: '.product-custom-tabs' });
    });
  
    afterEach(() => {
        vi.restoreAllMocks();
    });

    it("First tab should be show at first load", async () => {
        instance.init();

        const tabContent1 = document.querySelector<HTMLElement>('#tab--tab-1');
        const tabTitle1 = document.querySelector<HTMLElement>('[data-tab="tab--tab-1"]');

        expect(tabContent1?.classList.contains("selected")).toBe(true);
        expect(tabTitle1?.classList.contains("selected")).toBe(true);
    });
  });