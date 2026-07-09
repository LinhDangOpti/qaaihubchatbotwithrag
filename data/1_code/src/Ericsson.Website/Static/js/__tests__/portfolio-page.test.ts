import PortfolioPageHelpers from "@dotcom/typescripts/helpers/portfolio-page-helpers";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";

describe("tabs-manager", () => {
  let instance: PortfolioPageHelpers;

  beforeEach(() => {
    document.body.innerHTML = `
        <div class="product-families">
            <div class="product-link-image">
                <img alt="test" />
            </div>
        </div>

        <div class="product-custom-tabs"><img alt="test" /></div>

        <div class="productdesc-cnt"><a style="color: blue"><span style="color: red">test</span>></a></div>
      `;

    instance = new PortfolioPageHelpers();
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it("Data should be correct", async () => {
    instance.init();

    const productImage = document.querySelector<HTMLImageElement>(
      ".product-families .product-link-image img"
    );
    const customTabProductImage = document.querySelector<HTMLImageElement>(
      ".product-custom-tabs img"
    );
    const descriptionLink =
      document.querySelector<HTMLElement>(".productdesc-cnt a");
    const childNodes = descriptionLink?.querySelector("span");

    expect(productImage?.alt).toBe("");
    expect(customTabProductImage?.alt).toBe("");
    expect(descriptionLink?.getAttribute("style")).toBe(null);
    expect(childNodes?.getAttribute("style")).toBe(null);
  });
});
