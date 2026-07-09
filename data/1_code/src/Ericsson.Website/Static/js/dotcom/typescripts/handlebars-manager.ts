///// <reference path="../definitions/jquery.d.ts" />
///// <reference path="../definitions/require.d.ts" />
///// <reference path="../definitions/handlebars.d.ts" />
import "handlebars.runtime";
import { loadScript } from "./helpers/load-script";

interface HandlebarsManagerConfigModel {
  actionLinkTemplate: string;
}

class HandlebarsManager {
  actionLinkTemplate: string;
  actionLinks: NodeListOf<HTMLElement>;

  constructor({ actionLinkTemplate }: HandlebarsManagerConfigModel) {
    this.actionLinkTemplate = actionLinkTemplate;
    this.actionLinks = document.querySelectorAll<HTMLElement>(
      this.actionLinkTemplate
    );

    this.addEvents();
  }

  /**
   * Adds event listeners to action links.
   */
  addEvents() {
    this.actionLinks.forEach((actionLink) => {
      actionLink.addEventListener("click", this.onActionLinkClick.bind(this));
    });
  }

  /**
   * Handles the click event on action links.
   * 
   * @param {Event} event - The click event object.
   */
  onActionLinkClick(event: Event) {
    event.preventDefault();
    const target = event.currentTarget as HTMLElement;
    const data = {
      handlebarData: target.dataset.handlebarData || null,
      handlebarRenderTarget: target.dataset.handlebarRendertarget || null,
      handlebarTemplate: target.dataset.handlebarTemplate || null,
      extraBehavior: target.dataset.handlebarExtrabehavior || null,
    };

    if (data.handlebarData && data.handlebarTemplate) {
      loadScript(
        data.handlebarTemplate,
        true,
        "text/javascript"
      )
        .then((template) => {
          this.renderTemplate(data, template);
        })
        .catch(console.log);
    }
  }

  /**
   * Renders the template with the provided data.
   * 
   * @param {Object} data - The data to be used in the template.
   * @param {Function} template - The compiled Handlebars template function.
   */
  renderTemplate(data, template) {
    const target = document.querySelector<HTMLElement>(
      data.handlebarRendertarget
    );

    if (
      data.extraBehavior !== null &&
      data.extraBehavior["when"] === "beforerender"
    ) {
      this.handleExtraBehaviorBeforeRender(data);
    }

    if (target) {
      target.innerHTML = template(data.handlebarData);
    }

    window.dispatchEvent(new Event("GenericToggleManager-initialize"));

    if (
      data.extraBehavior !== null &&
      data.extraBehavior["when"] === "afterrender"
    ) {
      this.handleExtraBehaviorBeforeRender(data);
    }
  }

  /**
   * Handles extra behavior before rendering the template.
   * 
   * @param {Object} data - The data containing information for extra behavior.
   */
  handleExtraBehaviorBeforeRender(data) {
    const behavior = data.extraBehavior["behavior"];

    if (typeof behavior === "string") {
      switch (behavior) {
        case "emptytarget":
          const target =
            typeof data.extraBehavior["target"] === "string"
              ? document.querySelector<HTMLElement>(
                  data.extraBehavior["target"]
                )
              : "";

          target && (target.innerHTML = "");
          break;
        default:
          break;
      }
    }
  }
}

const handlebarsManager = new HandlebarsManager({
  actionLinkTemplate: "js-handlebars-loadtemplate",
});

export default HandlebarsManager;
export { handlebarsManager };
