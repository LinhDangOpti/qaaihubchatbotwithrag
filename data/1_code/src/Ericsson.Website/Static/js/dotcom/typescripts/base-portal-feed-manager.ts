class BasePortalFeedManager {
  feedUrl: string;
  contentAreaSelector: string | null;
  preRenderDataCheck?: (_self: BasePortalFeedManager, data) => boolean;
  selfAreaSelector: string | null;
  compiledTemplate: string | null | ((data) => void);
  [key: string]: any;

  constructor() {
    this.feedUrl = "";
    this.contentAreaSelector = null;
    this.selfAreaSelector = null;
    this.compiledTemplate = null;
  }

  /**
   * Logs an error message to the console.
   *
   * @param {any} base - An optional parameter representing the base object.
   * @param {any} e - An optional parameter representing the error message.
   */
  errorCallback(base?: any, e?: any) {
    console.log("Error: " + e);
  }

  /**
   * Renders the data using a template and updates the HTML content of the specified content area.
   *
   * @param {any} base - An optional parameter representing the base object.
   * @param {any} data - An optional parameter representing the data to be rendered.
   * @return {void} This function does not return a value.
   */
  renderDataUseTemplate(base?: any, data?: any) {
    const htmlContent =
      data && typeof base.compiledTemplate === "function"
        ? base.compiledTemplate(data)
        : "";
        
    if (htmlContent) {
      const contentPlaceholder = document.querySelector<HTMLElement>(base.selfAreaSelector)?.querySelectorAll<HTMLElement>(
        base.contentAreaSelector
      );

      contentPlaceholder?.forEach((item) => {
        item.innerHTML = htmlContent
      });
    }
  };

  /**
   * Triggers an AJAX request to the specified URL with optional input data.
   *
   * @param {Object} inputData - An optional object containing key-value pairs for the request parameters.
   * @return {Promise} A Promise that resolves with the JSON response from the server.
   * @throws {Error} If there is an error during the AJAX request.
   */
  triggerAjax(inputData?: { [key: string]: string }) {
    const ajaxOptions = {
      url: this.feedUrl
    };

    fetch(`${ajaxOptions.url}${inputData ? "?" + new URLSearchParams(Object.entries(inputData)) : ""}`)
      .then((response) => response.json())
      .then((data) => {
        let checkOk = true; // set to true for not (want to) check

        if (this.preRenderDataCheck && typeof this.preRenderDataCheck === "function") {
          checkOk = this.preRenderDataCheck(this, data);
        }

        if (checkOk) {
          this.renderDataUseTemplate(this, data);
        }
      })
      .catch((error) => {
        this.errorCallback && this.errorCallback(this, error);
      });
  };
}

export default BasePortalFeedManager;