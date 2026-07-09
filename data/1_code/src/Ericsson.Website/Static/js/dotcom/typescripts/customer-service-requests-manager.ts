import handlebarsTemplate from "@handlebars/businessportal/customerservicerequests.hbs";
import applicationListService from "./application-list-service";
import { CUSTOMER_SERVICE_REQUESTS_MANAGER } from "./helpers/apiEndpoints";

type HandlebarsTemplateType = typeof handlebarsTemplate;

interface ListServiceResponseModel {
  ToolList: {
    LinkTitle: string;
    DisplayType: string;
  }[];
}

interface CustomerServiceResponseModel {
  Result?: boolean;
  Data?: {
    EvCompcsrList?: {
      Items?: {
        CsrNo?: string;
        StpName?: string;
        Slogan?: string;
        StatusText?: string;
        RemedyProv?: string;
        SolProv?: string;
      }[];
    };
    EvMycsrList?: {
      Items?: {
        CsrNo?: string;
        StpName?: string;
        Slogan?: string;
        StatusText?: string;
        RemedyProv?: string;
        SolProv?: string;
      }[];
    };
  };
}

class CustomerServiceRequestsManager {
  uiPath: string;
  compiledTemplate: HandlebarsTemplateType;
  feedUrl: string;
  myCsrsAreaSelector: string;
  companyCsrsAreaSelector: string;
  areaNode: HTMLElement | null;
  preLoaderDivSelector: string;
  failureMessageSelector: string;
  tabSelector: string;
  firstTabSelector: string;
  secondTabSelector: string;
  seeAllButtonSelector: string;
  openInNewTab: boolean;
  hasCrsAccess: boolean;

  constructor(options: {
    uiPath: string;
    compiledTemplate: HandlebarsTemplateType;
    feedUrl: string;
    myCsrsAreaSelector: string;
    companyCsrsAreaSelector: string;
    selfAreaSelector: string;
    preLoaderDivSelector: string;
    failureMessageSelector: string;
    tabSelector: string;
    firstTabSelector: string;
    secondTabSelector: string;
    seeAllButtonSelector: string;
    openInNewTab: boolean;
    hasCrsAccess: boolean;
  }) {
    const {
      uiPath,
      compiledTemplate,
      feedUrl,
      myCsrsAreaSelector,
      companyCsrsAreaSelector,
      selfAreaSelector,
      preLoaderDivSelector,
      failureMessageSelector,
      tabSelector,
      firstTabSelector,
      secondTabSelector,
      seeAllButtonSelector,
      openInNewTab,
      hasCrsAccess
    } = options;

    this.uiPath = uiPath;
    this.compiledTemplate = compiledTemplate;
    this.feedUrl = feedUrl;
    this.myCsrsAreaSelector = myCsrsAreaSelector;
    this.companyCsrsAreaSelector = companyCsrsAreaSelector;
    this.areaNode = document.querySelector(selfAreaSelector);
    this.preLoaderDivSelector = preLoaderDivSelector;
    this.failureMessageSelector = failureMessageSelector;
    this.tabSelector = tabSelector;
    this.firstTabSelector = firstTabSelector;
    this.secondTabSelector = secondTabSelector;
    this.seeAllButtonSelector = seeAllButtonSelector;
    this.openInNewTab = openInNewTab;
    this.hasCrsAccess = hasCrsAccess;
  }

  /**
   * Initializes the CustomerServiceRequestsManager.
   * @returns {void}
   */
  init(): void {
    this.checkCsrAccess();
  }

  /**
   * Fetches and renders customer service data.
   * @async
   * @throws Will throw an error if the fetch operation fails.
   */
  async fetchAndRenderCustomerService() {
    try {
      const data = await this.fetchCustomerService();

      this.renderCustomerService(data);
      this.showMessageForDataInvalid(data)
      this.hidePreloader();
    } catch (error) {
      this.handleCustomerServiceError();
    }
  }

  /**
   * Fetches customer service data.
   * @async
   * @returns {Promise<CustomerServiceResponseModel>} The customer service data.
   * @throws Will throw an error if the fetch operation fails.
   */
  async fetchCustomerService(): Promise<CustomerServiceResponseModel> {
    try {
      const response = await fetch(this.feedUrl);

      return await response.json();
    } catch (error) {
      console.log("Error" + error);

      throw error;
    }
  }

  /**
   * Renders customer service data.
   * @param {CustomerServiceResponseModel} data - The customer service data.
   * @returns {void}
   */
  renderCustomerService(data: CustomerServiceResponseModel): void {
    if(!data.Result || !data.Data || !data.Data.EvCompcsrList || !data.Data.EvMycsrList || !data.Data.EvCompcsrList.Items || !data.Data.EvMycsrList.Items || !data.Data.EvCompcsrList.Items.length || !data.Data.EvMycsrList.Items.length) {
      return;
    }
    
    const myCsrsContent = this.compiledTemplate(data.Data.EvMycsrList);
    const myCsrsPlaceholder = this.areaNode?.querySelector(
      this.myCsrsAreaSelector
    );

    if (myCsrsPlaceholder) {
      myCsrsPlaceholder.innerHTML = myCsrsContent;
    }

    const companyCsrsContent = this.compiledTemplate(data.Data.EvCompcsrList);
    const companyCsrsPlaceholder = this.areaNode?.querySelector(
      this.companyCsrsAreaSelector
    );

    if (companyCsrsPlaceholder) {
      companyCsrsPlaceholder.innerHTML = companyCsrsContent;
    }

    this.showAreas();

    const seeAllButton = this.areaNode?.querySelector(this.seeAllButtonSelector);

    if (seeAllButton) {
      seeAllButton.classList.remove("hidden");

      if (this.openInNewTab) {
        const link = seeAllButton.querySelector("a");

        if (link) {
          link.target = "_blank";
        }
      }
    }
  }

  /**
   * Shows a message if the data is invalid.
   * @param {CustomerServiceResponseModel} data - The customer service data.
   * @returns {void}
   */
  showMessageForDataInvalid(data: CustomerServiceResponseModel): void {
    const show = !data.Result || !data.Data || !data.Data.EvCompcsrList || !data.Data.EvMycsrList || !data.Data.EvCompcsrList.Items || !data.Data.EvMycsrList.Items || !data.Data.EvCompcsrList.Items.length || !data.Data.EvMycsrList.Items.length;

    if(show && this.hasCrsAccess) {
      this.showMessage();
    }
  }

  /**
   * Handles an error that occurred during the fetch operation.
   * @returns {void}
   */
  handleCustomerServiceError(): void {
    this.hidePreloader();

    if (this.hasCrsAccess) {
      this.showMessage();
    }
  }

  /**
   * Shows a message.
   * @returns {void}
   */
  showMessage(): void {
    this.showAreas();
    this.showErrorMessage();
  }

  /**
   * Checks if the user has access to the CSR.
   * @returns {void}
   */
  checkCsrAccess(): void {
    applicationListService.loadDataAsync().then(({ ToolList }: ListServiceResponseModel) => {
      const csrTool = ToolList.find(item => item.LinkTitle.includes("CSR Online"));

      if (csrTool) {
        this.hasCrsAccess = true;
        this.openInNewTab = csrTool.DisplayType === "New";
      }

      this.fetchAndRenderCustomerService();
    });
  }

  /**
   * Shows the areas.
   * @returns {void}
   */
  showAreas(): void {
    const tabs = this.areaNode?.querySelector(this.tabSelector);
    if (tabs) {
      tabs.classList.remove("hidden");
    }

    const firstTab = this.areaNode?.querySelector(this.firstTabSelector);
    if (firstTab) {
      firstTab.classList.remove("hidden");
    }

    const secondTab = this.areaNode?.querySelector(this.secondTabSelector);
    if (secondTab) {
      secondTab.classList.remove("hidden");
    }
  }

  /**
   * Shows an error message.
   * @returns {void}
   */
  showErrorMessage(): void {
    const failureMessage = this.areaNode?.querySelector(this.failureMessageSelector);
    if (failureMessage) {
      failureMessage.classList.remove("hidden");
      if (this.openInNewTab) {
        const link = failureMessage.querySelector("a");
        if (link) {
          link.target = "_blank";
        }
      }
    }
  }

  /**
   * Hides the preloader.
   * @returns {void}
   */
  hidePreloader(): void {
    const preloaderDiv = this.areaNode?.querySelector(this.preLoaderDivSelector);
    if (preloaderDiv) {
      preloaderDiv.classList.add("hidden");
    }
  }
}

const customerServiceRequestsFeedManager = new CustomerServiceRequestsManager({
  uiPath: window["uibasepath"],
  compiledTemplate: handlebarsTemplate,
  feedUrl: CUSTOMER_SERVICE_REQUESTS_MANAGER,
  myCsrsAreaSelector: ".myCsrs-data",
  companyCsrsAreaSelector: ".companyCsrs-data",
  selfAreaSelector: ".service-request",
  preLoaderDivSelector: ".preloader",
  failureMessageSelector: ".Api__Status",
  tabSelector: "#tabs",
  firstTabSelector: "#first",
  secondTabSelector: "#second",
  seeAllButtonSelector: ".see-all",
  openInNewTab: false,
  hasCrsAccess: false
});

customerServiceRequestsFeedManager.init();

export default customerServiceRequestsFeedManager;
export { CustomerServiceRequestsManager };
