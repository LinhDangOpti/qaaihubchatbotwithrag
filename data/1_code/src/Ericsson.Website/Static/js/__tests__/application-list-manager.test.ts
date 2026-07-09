import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import DataLayerService from "@dotcom/typescripts/helpers/dataLayerService";
import applicationListManager from '@dotcom/typescripts/application-list-manager';
import applicationListService from '@dotcom/typescripts/application-list-service';

const appData = {
  LastVisitedApplicationData: { ApplicationName: "App1", ApplicationUrl: "/app1" },
  ToolList: [{ DisplayType: "Type1", Link: "/link2" }],
};

describe("applicationListManager", () => {
  let instance: DataLayerService;

  beforeEach(() => {
    document.body.innerHTML = `
      <div class="application-list-menu">
        <div class="application-list-area"></div>
      </div>
      <ul id="siteToggleDdl"></ul>
      <div class="application-list-area">
        <a href="/app" data-menu-click="TestApp"></a>
      </div>
    `;
  });

  afterEach(() => {
    //
  });

  it("should trigger ajax and load app list", async () => {
  
    applicationListService.loadDataAsync = vi.fn().mockResolvedValueOnce(appData);

    await applicationListManager.triggerAjax("6745636345");

    expect(applicationListService.loadDataAsync).toHaveBeenCalled();
    expect(document.querySelector("#siteToggleDdl li a")?.textContent).toBe("App1");
    expect(document.querySelector("#siteToggleDdl li a")?.getAttribute("href")).toBe("/app1");
    expect(document.querySelector(".application-list-area")?.innerHTML).not.toBe("");
  });

  it("should set up event listeners for click tracking", () => {
    const spy = vi.spyOn(DataLayerService, "sendMegaMenuEvent");

    applicationListManager.setupEvents();
    (document.querySelector(".application-list-area a") as HTMLElement).click();
    //console.log(typeof DataLayerService.sendMegaMenuEvent);

    // check click
    expect(spy).toHaveBeenCalledWith(
      expect.objectContaining({ menuItem: "App launcher", menuClick: "TestApp" })
    );
  });

  it("should track menu item clicks with event callback", () => {
    const fakeLink = document.createElement("a");
    fakeLink.dataset.menuClick = "AppClick";

    applicationListManager.menuItemTracking(fakeLink);

    expect(DataLayerService.sendMegaMenuEvent).toHaveBeenCalledWith(
      expect.objectContaining({ menuClick: "AppClick" })
    );
  });
});
