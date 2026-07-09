import Modal from "@eds-modules/modal.js";

class FeedbackManagerHelpers {
  statusList: { liked: number; disliked: number };
  submitButton: HTMLButtonElement;
  feedbackModal: HTMLElement;
  validators: {
    selector: string;
    validate: (element: HTMLTextAreaElement) => any;
  }[];
  feedbackResultContent: HTMLElement;
  formfeedbackContent: HTMLElement;
  reactionStatus: string;
  status: number;
  feedbackContent: HTMLTextAreaElement;

  constructor() {
    this.statusList = { liked: 1, disliked: 2 };
    this.submitButton = document.getElementById(
      "sendRequestFeedback"
    ) as HTMLButtonElement;
    this.feedbackModal =
      document.querySelector<HTMLElement>("#feedback-modal")!;
    this.feedbackContent = document.getElementById(
      "feedback-content"
    ) as HTMLTextAreaElement;
    this.validators = [];
    this.feedbackResultContent = document.querySelector<HTMLElement>(
      "#feedbackResultContent"
    )!;
    this.formfeedbackContent = document.querySelector<HTMLElement>(
      "#formfeedbackContent"
    )!;
    this.reactionStatus = "";
    this.status = 1;
  }

  registerEventHandler() {
    const reactionButtons = Array.from(
      document.querySelectorAll(
        ".feedback button"
      ) as NodeListOf<HTMLButtonElement>
    );
    if (reactionButtons.length) {
      reactionButtons.forEach((v) => {
        const reaction = v.getAttribute("reaction");
        v.onclick = (e) => {
          if (reaction) {
            this.reactionStatus = reaction;
            this.status = this.statusList[reaction];
            this.prepareModal(reaction);
            this.feedbackResultContent.innerHTML = "";
            this.formfeedbackContent.classList.remove("hidden");
            Modal.openWithCloseEvent(this.feedbackModal as unknown as null, this.resetModal);
          }
        };
      });
    }
    if (this.submitButton) {
      this.submitButton.onclick = (e) => {
        if (this.validateForm()) {
          const contentInput =
            this.feedbackContent && this.feedbackContent.value;
          const feedbackStick = document.querySelector(".sticky-feedback-fet");
          const currentUrl =
            feedbackStick && feedbackStick.getAttribute("data-url");
          this.submitButton.disabled = true;

          this.postData({
            rate: this.status,
            feedback: contentInput,
            url: currentUrl,
          }).then(res => res.json()).then((data: any) => {
            if (data.isSuccess === true) {
              this.feedbackResultContent.innerHTML =
                "The feedback was sent successfully.";
              this.formfeedbackContent.classList.add("hidden");
              this.resetModal();
              // Add GTM data layer
              window["dataLayer"].push({
                event: "submitFeedback",
                value: this.reactionStatus,
                url: currentUrl,
              });
            }
          });
        } else {
          console.log("Error while adding comment");
        }
      };
    }
  }

  populateError(element) {
    const errorElement = element.parentElement.querySelector("label.error");
    if (errorElement) {
      return;
    }
    const errorText = element.getAttribute("error-message");
    if (errorText) {
      element.parentElement.innerHTML += `<label class="error">${errorText}</label>`;
    }
  }

  cleanError(element) {
    const errorElement = element.parentElement.querySelector("label.error");
    if (errorElement) {
      errorElement.remove();
    }
  }

  validateForm() {
    let isValidate = true;

    if (this.validators) {
      for (const validator of this.validators) {
        const element = document.querySelector(
          validator.selector
        ) as HTMLTextAreaElement;
        const currentValidate = element && validator.validate(element);
        if (!currentValidate) {
          isValidate = false;
          this.populateError(element);
        } else {
          this.cleanError(element);
        }
      }
    }
    return isValidate;
  }

  prepareModal(status) {
    const reactionText = Array.from(
      document.querySelectorAll(
        "#formfeedbackContent .feedback-header"
      ) as NodeListOf<HTMLElement>
    );

    reactionText.forEach((v) => {
      if (v.classList.contains(status)) {
        v.style.display = "block";
      } else {
        v.style.display = "none";
      }
    });
  }

  resetModal() {
    if (this.feedbackContent) {
      this.feedbackContent.value = "";
      this.cleanError(this.feedbackContent);
    }
    this.submitButton.disabled = false;
  }

  registerValidator() {
    this.validators.push({
      selector: "#feedback-content",
      validate: (element) => {
        return element.value;
      },
    });
  }

  postData(formData) {
    return fetch("/api/feedback/save", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(formData),
    });
  }

  init() {
    this.registerValidator();
    this.registerEventHandler();
  }
}

export default FeedbackManagerHelpers;
