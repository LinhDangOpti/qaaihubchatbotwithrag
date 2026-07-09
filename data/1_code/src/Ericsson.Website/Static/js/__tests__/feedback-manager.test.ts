import FeedbackManagerHelpers from "@dotcom/typescripts/helpers/feedback-manager-helpers";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";

const sleep = (ms) => new Promise((resolve) => setTimeout(resolve, ms));

describe("feedback manager", () => {
  let instance: FeedbackManagerHelpers;

  beforeEach(() => {
    document.body.innerHTML = `
        <div id="sendRequestFeedback"></div>
        <div id="feedback-modal"></div>
        <input id="feedback-content" value="test" />
        <div id="feedbackResultContent"></div>
        <div id="formfeedbackContent" class="hidden"><div class="feedback-header liked"></div></div>
        <div class="feedback"><button reaction="liked">button</button></div>
        <div class="sticky-feedback-fet" data-url="url"></div>
        <div class="modal"></div>
      `;
    global.dataLayer = [];

    // Mock the global fetch function to avoid real network calls
    global.fetch = vi.fn().mockResolvedValue({
      json: () =>
        Promise.resolve({
          isSuccess: true
        }),
    });

    instance = new FeedbackManagerHelpers();
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it("validators should be register", async () => {
    instance.init();

    expect(instance.validators.length).toBe(1);

    const data = instance.validators[0];

    expect(data.selector).toBe("#feedback-content");
    expect(data.validate).toBeInstanceOf(Function);
  });

  it("reactionButton click should be set correct data", async () => {
    instance.init();

    const reactionButton =
      document.querySelector<HTMLButtonElement>(".feedback button");
    const feedbackHeader =
      document.querySelector<HTMLDivElement>(".feedback-header");
    const modal = document.querySelector<HTMLDivElement>(".modal");

    reactionButton?.click();

    expect(feedbackHeader?.style.display).toBe("block");
    expect(instance.formfeedbackContent.classList.contains("hidden")).toBe(
      false
    );
    expect(instance.reactionStatus).toBe("liked");
    expect(instance.status).toBe(1);
  });

  it("submitButton click should be set correct data", async () => {
    instance.init();
    instance.formfeedbackContent.classList.remove("hidden");

    instance.submitButton.click();

    const feedbackStick = document.querySelector(".sticky-feedback-fet");
    const currentUrl = feedbackStick && feedbackStick.getAttribute("data-url");

    expect(global.fetch).toBeCalled();

    await sleep(2000);
    expect(instance.feedbackResultContent.innerHTML).toBe(
      "The feedback was sent successfully."
    );
    expect(instance.formfeedbackContent.classList.contains("hidden")).toBe(
      true
    );
    expect(global.dataLayer.length).toBe(1);
    expect(global.dataLayer[0].event).toBe("submitFeedback");
    expect(global.dataLayer[0].value).toBe(instance.reactionStatus);
    expect(global.dataLayer[0].url).toBe(currentUrl);
  });
});
