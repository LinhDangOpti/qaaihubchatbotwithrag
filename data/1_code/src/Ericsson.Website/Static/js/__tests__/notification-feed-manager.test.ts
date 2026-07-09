import BasePortalFeedManager from "@dotcom/typescripts/base-portal-feed-manager";
import { fetchAndRenderData } from "@dotcom/typescripts/helpers/notification-feed-manager-helpers";
import { describe, beforeEach, afterEach, vi, it, expect } from "vitest";
import handlebarsTemplate from "@handlebars/businessportal/notificationslistaccordion.hbs";

describe("notification-feed-manager", () => {
  beforeEach(() => {
    // Set up a mock DOM
    document.body.innerHTML = `
          <div class="notification-feed-block"><div class="preloader"></div></div>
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

  it("fetchAndRenderData should be call fetch correctly", async () => {
    const notificationManager = new BasePortalFeedManager();
    notificationManager.accountInfoUrl = "/api/account/getAccountInfo";
    notificationManager.readNotificationsUrl = "/api/portal/readNotifications";
    notificationManager.uiPath = window["uibasepath"];
    notificationManager.compiledTemplate = handlebarsTemplate;
    notificationManager.feedUrl = "/api/portal/notificationsFeed";
    notificationManager.contentAreaSelector = ".feed-data";
    notificationManager.selfAreaSelector = ".notification-feed-block";
    notificationManager.preLoaderDivSelector = ".preloader";
    notificationManager.failureMessageSelector = ".Api__Status";
    notificationManager.seeAllButtonSelector = ".see-all";
    notificationManager.profileDataStorageSuffix = "_profileData";
    notificationManager.accId = "";
    notificationManager.noResultSelector = ".no-result";

    const accountAjaxRequest = {
      url: notificationManager.accountInfoUrl,
    };

    await fetchAndRenderData(notificationManager, accountAjaxRequest);

    expect(fetch).toHaveBeenCalledWith(notificationManager.accountInfoUrl);
  });

  it("fetchAndRenderData should be handle empty response", async () => {
    const notificationManager = new BasePortalFeedManager();
    notificationManager.accountInfoUrl = "/api/account/getAccountInfo";
    notificationManager.readNotificationsUrl = "/api/portal/readNotifications";
    notificationManager.uiPath = window["uibasepath"];
    notificationManager.compiledTemplate = handlebarsTemplate;
    notificationManager.feedUrl = "/api/portal/notificationsFeed";
    notificationManager.contentAreaSelector = ".feed-data";
    notificationManager.selfAreaSelector = ".notification-feed-block";
    notificationManager.preLoaderDivSelector = ".preloader";
    notificationManager.failureMessageSelector = ".Api__Status";
    notificationManager.seeAllButtonSelector = ".see-all";
    notificationManager.profileDataStorageSuffix = "_profileData";
    notificationManager.accId = "";
    notificationManager.noResultSelector = ".no-result";

    const accountAjaxRequest = {
      url: notificationManager.accountInfoUrl,
    };

    await fetchAndRenderData(notificationManager, accountAjaxRequest);

    expect(notificationManager.accId).toEqual("");
  });

  it("fetchAndRenderData should be handle data response", async () => {
    // Mock fetch response
    (global.fetch as any).mockResolvedValue({
      json: () =>
        Promise.resolve({
          Result: true,
          Data: {
            CustomerProfile: {
              AccountId: "123",
            },
          },
        }),
    });
    
    const notificationManager = new BasePortalFeedManager();
    notificationManager.accountInfoUrl = "/api/account/getAccountInfo";
    notificationManager.readNotificationsUrl = "/api/portal/readNotifications";
    notificationManager.uiPath = window["uibasepath"];
    notificationManager.compiledTemplate = handlebarsTemplate;
    notificationManager.feedUrl = "/api/portal/notificationsFeed";
    notificationManager.contentAreaSelector = ".feed-data";
    notificationManager.selfAreaSelector = ".notification-feed-block";
    notificationManager.preLoaderDivSelector = ".preloader";
    notificationManager.failureMessageSelector = ".Api__Status";
    notificationManager.seeAllButtonSelector = ".see-all";
    notificationManager.profileDataStorageSuffix = "_profileData";
    notificationManager.accId = "";
    notificationManager.noResultSelector = ".no-result";

    const accountAjaxRequest = {
      url: notificationManager.accountInfoUrl,
    };

    await fetchAndRenderData(notificationManager, accountAjaxRequest);

    const url =
      notificationManager.feedUrl + "?accountId=" + notificationManager.accId;
    const preloader = document.querySelector(".preloader");

    expect(notificationManager.accId).toEqual("123");
    expect(fetch).toHaveBeenCalledWith(url);
    expect(fetch).toHaveBeenCalledTimes(2);
    expect(preloader?.classList.contains("hidden")).toBe(true);
  });
});
