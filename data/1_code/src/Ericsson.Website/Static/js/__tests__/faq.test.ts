import { EventDataLayerNames } from "@dotcom/typescripts/helpers/dataLayerService";
import FaqHelpers from "@dotcom/typescripts/helpers/faq-helpers";
import { checkConsentLoaded } from "@dotcom/typescripts/helpers/showConsentScreen";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";

describe("faq", () => {
  let instance: FaqHelpers;

  beforeEach(() => {
    document.body.innerHTML = `
        <div class="accordion">
          <div class="accordion-item">
            <div class="accordion-title"></div>
          </div>
        </div>
      `;
    global.dataLayer = [];

    instance = new FaqHelpers();
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it("accordion should be open", async () => {
    instance.init();

    const accordionTitleNode =
      document.querySelector<HTMLElement>(".accordion-title");

    accordionTitleNode?.click();

    checkConsentLoaded().finally(() => {
      vi.runAllTimers();

      
    expect(global.dataLayer.length).toBe(1);
    expect(global.dataLayer.event).toBe(EventDataLayerNames.EXPAND_CLICK);
    expect(global.dataLayer.blockName).toBe(accordionTitleNode?.textContent || undefined);
  }).catch(console.log);
    expect(
      accordionTitleNode?.closest(".accordion-item")?.classList.contains("open")
    ).toBe(true);
  });
});
