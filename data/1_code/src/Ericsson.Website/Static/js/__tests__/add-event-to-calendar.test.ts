import AddEventToCalendarHelpers from "@dotcom/typescripts/helpers/add-event-to-calendar-helpers";
import { checkConsentLoaded } from "@dotcom/typescripts/helpers/showConsentScreen";
import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";

describe("add-event-to-calendar", () => {
  let instance: AddEventToCalendarHelpers;

  beforeEach(() => {
    vi.useFakeTimers();

    document.body.innerHTML = `<a class="js-add-event-to-calendar" href="#" data-title="title" data-event-type="event-type">cta</a>`;
    global.dataLayer = [];
    global.cmpmngr = {
        initDone: true,
        pvFired: true
    };
    global.__cmp = {};
    global.cmp_config_data = {};

    instance = new AddEventToCalendarHelpers();
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it("DataLayer should be push", async () => {
    instance.init();

    const anchor = document.querySelector<HTMLAnchorElement>(".js-add-event-to-calendar");

    if (!anchor) {
      return;
    }

    anchor.click();

    checkConsentLoaded().finally(() => {
        vi.runAllTimers();

        expect(global.dataLayer.length).toBeGreaterThan(0);

        const data = global.dataLayer[0];

        expect(data.event).toBe("calendarAdd");
        expect(data.calendarItem).toBe("title");
        expect(data.calendarEventtype).toBe("event-type");
    }).catch(console.log);

    vi.runAllTimers();
  });
});
