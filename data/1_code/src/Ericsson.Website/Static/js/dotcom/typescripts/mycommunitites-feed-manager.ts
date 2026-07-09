/* eslint-disable */
import './string-extensions';

import { PublicClientApplication } from '@azure/msal-browser';
import {
    BusinessPortalApiService,
} from '@dotcom/typescripts/services/business-portal-service';
import handlebarDetailDocumentTemplate
    from '@handlebars/businessportal/community-feed-details.hbs';
import handlebarsTemplate from '@handlebars/businessportal/community-feed.hbs';

import Accordion from '../../eds-modules/accordion.js';
import { SpinnerHelper } from './helpers/spinner-helper';

const configuration = window.ssoConfiguration;
const msalConfiguration = {
    auth: { ...configuration },
    cache: {
        cacheLocation: "localStorage",
        storeAuthStateInCookie: false,
    },
};
const msalInstance = new PublicClientApplication(msalConfiguration);

const sites: SiteDetail[] = [];
const siteDocuments: Record<string, DocumentDetail[]> = {};
const compiledTemplate = handlebarsTemplate;
const feedUrl = "/api/portal/communitiesFeed";
const updateCommunityUrl = "/api/portal/readCommunitiesFeed";
const documentListUrl = "/api/portal/communitiesFeed/siteDocuments"
const contentAreaSelector = ".feed-data";
const selfAreaSelector = '.communities-feed';
const preLoaderDivSelector = '.preloader';
const failureMessageSelector = '.Api__Status';
const seeAllButtonSelector = ".see-all";
const noResultSelector = '.no-result';
const businessPortalService = new BusinessPortalApiService();

const formatDate = (date) => {
    const today = new Date();
    const isToday = today.getDate() === date.getDate() && today.getMonth() === date.getMonth() && today.getFullYear() === date.getFullYear();

    if (isToday) {
        return "today";
    }

    const formattedDate = `${months[date.getMonth()]} ${formattedGetDate(date.getDate())}, ${date.getFullYear()}`;
    return formattedDate;
};

const formattedGetDate = (value) => {
    if (value.toString().length === 1) {
        return "0" + value;
    }
    return value;
};

const updateLinks = (accountId) => {
    const seeAllButton = document.querySelector<HTMLElement>(selfAreaSelector)?.querySelector<HTMLElement>(seeAllButtonSelector);
    const linkTag = seeAllButton?.querySelectorAll<HTMLElement>("a");

    linkTag?.forEach(item => {
        if (item) {
            item.setAttribute("href", `${item.getAttribute("href")?.format(accountId)}`);
        }
    });
};


const renderView = (sites: SiteDetail[]) => {
    const htmlContent = compiledTemplate({ Sites: sites });
    const contentPlaceholder = document.querySelector<HTMLElement>(selfAreaSelector)?.querySelectorAll<HTMLElement>(contentAreaSelector);

    contentPlaceholder?.forEach(item => {
        item.innerHTML = htmlContent
    })

    contentPlaceholder && contentPlaceholder[0] && Accordion.init(contentPlaceholder[0]);

    // Select all elements with class "accordion-item"
    const accordionItems = document.querySelectorAll<HTMLElement>('.accordion-item');

    // Add event listener to each element
    accordionItems.forEach(item => {
        item.addEventListener('click', async (event) => {
            handleSiteClick(event, item)
        });
    });
    showSeeAllButton();
};

const renderDetailItemsView = (containerElement: HTMLElement, documents: DocumentDetail[]) => {
    const detailAreaElement = containerElement.querySelector('.accordion-details');
    if (!detailAreaElement) {
        return;
    }

    const htmlContent = handlebarDetailDocumentTemplate({ Documents: documents });
    detailAreaElement.innerHTML = htmlContent;

}

const populateSiteDocumentsView = async (siteElement: HTMLElement) => {
    const detailElement = siteElement.querySelector('.accordion-details');
    if (!detailElement) {
        return false;
    }
    try {

        let initState = siteElement.dataset.initializationState;
        if (initState == InitState.Initializing) {
            console.warn('Site documents are initializing')
            return false;
        }
        if (initState == InitState.InitlializedSuccess) {
            return true;
        }
        siteElement.dataset.initializationState = InitState.Initializing;
        const siteId = siteElement.dataset.id;
        if (!siteId) {
            console.warn('No site found for site element ', siteElement)
            return false;
        }
        const site = sites.find(s => s.Id == siteId);
        if (!site) {
            console.warn('No site found for site id ', siteId)
            return false;
        }

        SpinnerHelper.showSpinner(detailElement)
        const documents = await getSiteDocuments(site);
        renderDetailItemsView(siteElement, documents);

        siteElement.dataset.initializationState = InitState.InitlializedSuccess;
        return true;
    } catch (error) {
        siteElement.dataset.initializationState = InitState.InitlializedFail;
        throw error;
    } finally {
        SpinnerHelper.hideSpinner(detailElement);
    }

}

const handleSiteClick = async (event: Event, siteElement: HTMLElement) => {
    const isPopulatedDocs = await populateSiteDocumentsView(siteElement);
    if (isPopulatedDocs) {
        // Call the event handler
        await accordionOnClickHandler(siteElement);
    }
}

const showNoResult = () => {
    const noResultArea = document.querySelector<HTMLElement>(selfAreaSelector)?.querySelectorAll<HTMLElement>(noResultSelector);

    noResultArea?.forEach(item => {
        item.classList.remove("hidden");
    });
};

const showSeeAllButton = () => {
    const seeAllButton = document.querySelector<HTMLElement>(selfAreaSelector)?.querySelectorAll<HTMLElement>(seeAllButtonSelector);

    seeAllButton?.forEach(item => {
        item.classList.remove("hidden");
    });
};

const showErrorMessageDiv = () => {
    const failureMessage = document.querySelector<HTMLElement>(selfAreaSelector)?.querySelectorAll<HTMLElement>(failureMessageSelector);

    failureMessage?.forEach(item => {
        item.classList.remove("hidden");
    });
};

const hidePreLoader = () => {
    const preloaderDiv = document.querySelector<HTMLElement>(selfAreaSelector)?.querySelectorAll<HTMLElement>(preLoaderDivSelector);

    preloaderDiv?.forEach(item => {
        item.classList.add("hidden");
    });
};

const months = ["JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC"];


const fetchListDocumentsFromApi = async (sitesUrls: string[], userToken: string) => {
    const requestData = {
        spoToken: userToken,
        siteUrls: sitesUrls
    };
    return await businessPortalService.postData<SiteDocument[]>(documentListUrl, requestData);
}

const getSiteDocuments = async (site: SiteDetail) => {
    const fetchedDocs = siteDocuments[site.SiteUrl];
    if (fetchedDocs) {
        return fetchedDocs;
    }
    const siteUrls = [site.SiteUrl];
    const userToken = await authenticateUser();
    if (!userToken || !userToken.accessToken) {
        throw new Error("User must authenticate to get sharepoint documents");
    }
    let siteDocs = await fetchListDocumentsFromApi(siteUrls, userToken.accessToken);
    const currentSiteDocs = siteDocs.find(d => d.SiteUrl == site.SiteUrl);
    if (!currentSiteDocs) {
        return [];
    }
    const documents = (currentSiteDocs.Documents || []).map(d => {
        if (!d.LastModifiedTime) {
            return d;
        }
        d.EditedOnText = formatDate(new Date(d.LastModifiedTime))
        return d;
    })

    siteDocuments[site.SiteUrl] = documents;
    return documents;
}

const triggerAjax = async () => {
    try {
        const listSitesResponse = await businessPortalService.getData<SitesResponse>(feedUrl);

        const listSites = listSitesResponse?.Sites || [];
        sites.push(...listSites);
        if (!listSites.length) {
            showNoResult();
            return;
        }
        renderView(sites);

    } catch (error) {
        console.error(error);
        showNoResult();
        showErrorMessageDiv();
    }
    finally {
        hidePreLoader();
    }
};
const accordionOnClickHandler = async (siteElement: HTMLElement) => {
    try {
        const isRead = siteElement.dataset.isread === "true";
        if (isRead) {
            return;
        }
        const input = {
            Id: siteElement.dataset.id
        };

        await businessPortalService.postData(updateCommunityUrl, input);
        siteElement.setAttribute("data-isread", "true");
        const icon = siteElement.querySelector(".icon-alarm-level3");
        if (icon) {
            icon.classList.remove("icon-alarm-level3");
        }

    } catch (error) {
        console.error(error)
    }

};

const authenticateUser = async () => {
    try {
        await msalInstance.initialize();
        const activeAccount = msalInstance.getActiveAccount();
        let shouldLogin = false;
        if (activeAccount && activeAccount.idTokenClaims) {
            const idTokenClaims = activeAccount.idTokenClaims;
            shouldLogin = (idTokenClaims.exp ?? 0) * 1000 < Date.now();

        } else {
            shouldLogin = true;
        }
        if (shouldLogin) {
            const loginRequest = {
                scopes: configuration.scopes,
            };
            const authenticationResult = await msalInstance.loginPopup(loginRequest);
            msalInstance.setActiveAccount(authenticationResult.account);
            return authenticationResult;
        }
        const token = await msalInstance.acquireTokenSilent({ scopes: configuration.scopes });
        return token;

    } catch (error) {
        console.error("Request token fail: ", error)
        return undefined;
    }

}

export { triggerAjax, updateLinks };

type SiteDetail = {
    Id: string;
    SiteName: string;
    SiteUrl: string;
    IsRead: boolean;
    Documents: DocumentDetail[];
    IsPopulateDocuments: boolean;
}

type SitesResponse = {
    Sites?: SiteDetail[]
}
type SiteDocument = {
    SiteUrl: string;
    Message: string;
    Documents: DocumentDetail[];
}
type DocumentDetail = {
    DocTitle: string;
    LastModifiedTime?: string;
    EditedOnText?: string;
    LinkingUrl: string;
    ModifiedBy: string;
    ParentLink: string;
    SiteUrl: string;
}
enum InitState {
    None = "none",
    Initializing = "initializing",
    InitlializedSuccess = "initlialized-sucesss",
    InitlializedFail = "initlialized-fail"
}