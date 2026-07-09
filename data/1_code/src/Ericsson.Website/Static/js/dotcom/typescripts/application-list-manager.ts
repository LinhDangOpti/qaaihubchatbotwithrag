import handlebarsTemplate from "@handlebars/businessportal/applicationlist.hbs";
import applicationListService from './application-list-service';
import "./string-extensions";
import DataLayerService from "./helpers/dataLayerService";

interface ApplicationListManager {
  uiPath: string;
  compiledTemplate: ((data: any) => string) | null;
  contentAreaSelector: string;
  selfAreaSelector: string;
  triggerAjax: (accountId: string) => void;
  setupEvents: () => void;
  menuItemTracking: (elm: HTMLAnchorElement, callback?: () => void) => void;
}

const applicationListManager: ApplicationListManager = {
  uiPath: window["uibasepath"],
  compiledTemplate: handlebarsTemplate,
  contentAreaSelector: ".application-list-area",
  selfAreaSelector: '.application-list-menu',
  triggerAjax(accountId: string) {
    applicationListService
      .loadDataAsync()
      .then((data) => {
        const lastVisitedApplicationData = data.LastVisitedApplicationData;
        const toolList = data.ToolList;

        appendLastVisitedApp(lastVisitedApplicationData);
        if (toolList.length) {
          toolList[0].Link = toolList[0].Link.format(accountId);

          toolList.forEach((app) => {
            app.NewTab = app.DisplayType === "New";
          });
        }

        const htmlContent = this.compiledTemplate!(toolList);
        const contentPlaceholder = document.querySelector(this.selfAreaSelector)?.querySelectorAll<HTMLElement>(this.contentAreaSelector);

        contentPlaceholder?.forEach(item => {
          item.innerHTML = htmlContent;
        });

        this.setupEvents();
      });
  },
  setupEvents() {
    document.querySelectorAll<HTMLAnchorElement>('.application-list-area a').forEach((element) => {
      element.addEventListener('click', (evt) => {
        const target = evt.target as HTMLAnchorElement;
        const elm = target.closest("a");

        if(!elm) {
          return;
        }

        if (elm?.getAttribute('target') === '_blank') {
          this.menuItemTracking(elm);
        } else {
          evt.preventDefault();
          this.menuItemTracking(elm, () => {
            location.href = elm?.getAttribute('href') || "";
          });
        }
      });
    });
  },
  menuItemTracking(elm: HTMLAnchorElement, callback?: () => void) {
    window.dataLayer = window.dataLayer || [];
    if (callback !== undefined) {
      DataLayerService.sendMegaMenuEvent({
        'menuItem': 'App launcher',
        'menuClick': elm.dataset.menuClick,
        'eventCallback': callback,
        'eventTimeout': 2000,
      });
    } else {
      DataLayerService.sendMegaMenuEvent({
        'menuItem': 'App launcher',
        'menuClick': elm.dataset.menuClick,
      });
    }
  },
};

function appendLastVisitedApp(data: any) {
  if (!data) {
    return;
  }

  const li = document.createElement("li");
  const a = document.createElement("a");
  a.innerText = data.ApplicationName;
  a.href = data.ApplicationUrl;
  a.setAttribute("data-menu-click", data.ApplicationName);
  li.appendChild(a);

  const siteToggleDdl = document.getElementById("siteToggleDdl");
  siteToggleDdl?.appendChild(li);
}

export default applicationListManager;
