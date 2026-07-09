import { currentViewport, DEVICES } from "./helpers/breakpoint";
import DataLayerService from "./helpers/dataLayerService";

class ExpandingTextBlock {
  private readonly element: HTMLElement;
  private readonly content: HTMLElement | null | undefined;
  private button: HTMLElement | null | undefined;
  private readonly initHtml: string;
  private initMaxHeight?: number;
  private readonly initMaxHeightDesktop: number;
  private readonly initMaxHeightMobile: number;
  private previousWidth: number;
  private contentChangeTimeout?: ReturnType<typeof setTimeout>;

  constructor(element: HTMLElement) {
    this.element = element;
    this.initMaxHeightDesktop =
      Number.parseFloat(
        element.style.getPropertyValue("--max-height-desktop")
      ) + 40;
    this.initMaxHeightMobile =
      Number.parseFloat(element.style.getPropertyValue("--max-height-mobile")) +
      40;
    this.content = this.element.querySelector<HTMLElement>(
      ".expanding-text-block__content"
    );
    this.initHtml = this.content?.innerHTML ?? "";
    this.previousWidth = this.element.offsetWidth;
  }

  init() {
    this.button = this.createButton();

    this.addEventListeners();

    this.createObserver();

    this.scheduleContentChange();
  }

  createObserver() {
    const resizeObserver = new ResizeObserver((entries) => {
      for (let entry of entries) {
        const newWidth = entry.contentRect.width;

        if (Math.abs(newWidth - this.previousWidth) > 1) {
          this.scheduleContentChange();
          this.previousWidth = newWidth;
        }
      }
    });

    resizeObserver.observe(this.element);
  }

  scheduleContentChange() {
    this.contentChangeTimeout && clearTimeout(this.contentChangeTimeout);

    this.contentChangeTimeout = setTimeout(() => {
      this.setMaxHeight();
      this.processContentChange();
    }, 100);
  }

  setMaxHeight() {
    if (currentViewport() === DEVICES.DESKTOP) {
      this.initMaxHeight = this.initMaxHeightDesktop;
    } else {
      this.initMaxHeight = this.initMaxHeightMobile;
    }
  }

  processContentChange() {
    if (!this.content || !this.initMaxHeight) return;

    this.setHeightAuto();
    this.content.innerHTML = this.initHtml;

    const beginHeight = this.content.scrollHeight;
    this.content.style.removeProperty("--max-height");
    this.content.style.removeProperty("--height");

    const scrollHeight = this.content.scrollHeight;

    if (scrollHeight > this.initMaxHeight) {
      this.button && this.element?.append(this.button);

      this.truncateRecursive();

      this.content.style.setProperty(
        "--height",
        this.content.scrollHeight + "px"
      );
      this.content.style.setProperty("--max-height", beginHeight + "px");
    } else {
      this.button?.remove();
    }

    const isExpanded = this.button?.getAttribute("aria-expanded") === "true";

    // if the content is expanded, keep current state
    if (isExpanded) {
      this.readMore();
    }
  }

  createButton() {
    const button = document.createElement("button");
    button.classList.add(
      "expanding-text-block__expand-button"
    );

    button.setAttribute("aria-expanded", "false");
    button.setAttribute("aria-controls", this.element.dataset.buttonId ?? "");
    button.dataset.readMore = this.element.dataset.readMore ?? "";
    button.dataset.readLess = this.element.dataset.readLess ?? "";

    this.setInnerHTMLButton(button, button.dataset.readMore ?? "", true);

    return button;
  }

  addEventListeners() {
    this.button?.addEventListener("click", () => {
      this.toggleContent();
    });

    this.content?.addEventListener(
      "transitionend",
      this.handleTransitionEnd.bind(this)
    );
  }

  handleTransitionEnd() {
    this.shouldTruncateContent();
  }

  shouldTruncateContent() {
    if (!this.element.classList.contains("expanded")) {
      this.truncateRecursive();
    }
  }

  toggleContent() {
    if (!this.button || !this.content) return;

    const isExpanded = this.button?.getAttribute("aria-expanded") === "true";

    if (isExpanded) {
      this.readLess();
    } else {
      this.readMore();
    }
  }

  readLess() {
    if (!this.button || !this.content) return;

    this.element.classList.remove("expanded");
    this.button.setAttribute("aria-expanded", "false");

    this.setInnerHTMLButton(
      this.button,
      this.button.dataset.readMore ?? "",
      true
    );
  }

  setInnerHTMLButton(button: HTMLElement, text: string, isReadMore: boolean) {
    if (!button) return;

    const icon = isReadMore ? "icon-chevron-down" : "icon-chevron-up";

    button.innerHTML = text
      ? `<span>${text}</span> <span aria-hidden="true" class="icon ${icon}"></span>`
      : "";
  }

  readMore() {
    if (!this.button || !this.content) return;

    this.content.innerHTML = this.initHtml;
    this.element.classList.add("expanded");
    this.button.setAttribute("aria-expanded", "true");

    this.setInnerHTMLButton(
      this.button,
      this.button.dataset.readLess ?? "",
      false
    );

    this.dataLayerPush();
  }

  dataLayerPush() {
    const blockId =
      this.element.closest<HTMLElement>(".block")?.dataset.contentId;
    const blockName = this.element.closest<HTMLElement>(".block")?.dataset.contentName;

    DataLayerService.sendExpandingTextClick({
      expandingtextItem: (blockId ?? "") + " " + (blockName ?? ""),
    });
  }

  truncateRecursive() {
    if (!this.content || !this.initMaxHeight) return;

    this.setHeightAuto();

    let iterations = 0;
    const maxIterations = 10000; // safety

    while (
      this.content.scrollHeight > this.initMaxHeight &&
      iterations++ < maxIterations
    ) {
      const lastNode = this.findLastLeafNode(this.content);

      if (!lastNode) {
        break;
      }

      this.truncateNode(lastNode);

      // Cleanup empty parents recursively
      this.cleanupEmptyParents(lastNode.parentNode);
    }

    // remove style height
    this.removeSetHeight();
  }

  removeSetHeight() {
    if (!this.content) return;

    this.content.style.height = "";
    this.content.style.maxHeight = "";
  }

  setHeightAuto() {
    if (!this.content) return;

    this.content.style.height = "initial";
    this.content.style.maxHeight = "initial";
  }

  findLastLeafNode(node: Node) {
    // DFS from the end: prioritize text node
    for (let i = node.childNodes.length - 1; i >= 0; i--) {
      const child = node.childNodes[i];

      // Text node has content → return
      if (child.nodeType === Node.TEXT_NODE && child.textContent?.trim()) {
        return child;
      }

      // Element: recurse deep
      if (child.nodeType === Node.ELEMENT_NODE) {
        const deepLeaf = this.findLastLeafNode(child);

        if (deepLeaf) return deepLeaf;

        // If element is empty → candidate to remove
        if (!this.hasContent(child)) return child;
      }
    }
    return null;
  }

  truncateNode(node: Node) {
    if (node.nodeType === Node.TEXT_NODE) {
      let text = node.textContent;

      // Truncate by word
      const words = text?.trimEnd().split(/\s+/);

      if (words && words.length > 1) {
        words.pop();
        node.textContent = words.join(" ");
      } else {
        node.textContent = ""; // Empty → will cleanup
      }
    } else if (node.nodeType === Node.ELEMENT_NODE) {
      // Remove empty element
      (node as Element).remove();
    }
  }

  hasContent(node: Node) {
    const children = Array.from(node.childNodes);

    return children.some((child) => {
      if (child.nodeType === Node.TEXT_NODE && child.textContent?.trim())
        return true;
      if (child.nodeType === Node.ELEMENT_NODE && this.hasContent(child))
        return true;
    });
  }

  cleanupEmptyParents(node: Node) {
    // Recurse up: remove empty elements
    while (
      node &&
      node !== document.body &&
      (node.childNodes.length === 0 ||
        (node.childNodes.length === 1 &&
          node.childNodes[0].nodeType === Node.TEXT_NODE &&
          node.childNodes[0].textContent?.trim() === ""))
    ) {
      const parent = node.parentNode as Node;

      if (parent && parent !== parent.previousSibling) {
        (node as Element).remove();
      }

      node = parent;
    }
  }
}

const elements = document.querySelectorAll<HTMLElement>(
  ".expanding-text-block"
);

elements.forEach((element) => {
  const expandingTextBlock = new ExpandingTextBlock(element);
  expandingTextBlock.init();
});

export { ExpandingTextBlock };
