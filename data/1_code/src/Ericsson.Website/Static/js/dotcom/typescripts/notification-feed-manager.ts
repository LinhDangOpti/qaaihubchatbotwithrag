import handlebarsTemplate from "@handlebars/businessportal/notificationslistaccordion.hbs";
import BasePortalFeedManager from "./base-portal-feed-manager";
import { fetchAndRenderData } from "./helpers/notification-feed-manager-helpers";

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
notificationManager.noResultSelector = '.no-result';

const accountAjaxRequest = {
  url: notificationManager.accountInfoUrl
};

fetchAndRenderData(notificationManager, accountAjaxRequest);
