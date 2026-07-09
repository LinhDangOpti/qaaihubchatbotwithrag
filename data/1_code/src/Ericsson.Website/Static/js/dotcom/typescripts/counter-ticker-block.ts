import Counter from "./helpers/counter";

const CounterTickerBlock = {
    /**
     * Initializes the counter block by setting the height of each counter block item and creating a counter.
     *
     * @return {void} This function does not return anything.
     */
    init() {
        document.querySelectorAll(".counterblock-container").forEach(counterblockItem => {
            CounterTickerBlock.setHeight(counterblockItem as HTMLElement);
        });

        this.createCounter();
    },

    /**
     * Calculates the total height of the children elements within each counter-block-item
     * and sets the height of the parent element to the maximum height of its children.
     *
     * @return {void} This function does not return anything.
     */
    checkHeight: (): void => {
        const counterBlockItems = document.querySelectorAll(".counter-block-item");

        counterBlockItems.forEach(counterBlockItem => {
            const blockItem = counterBlockItem as HTMLElement;
            let total = 0;
            const padding = parseInt(getComputedStyle(blockItem).paddingTop) * 2;

            Array.from(blockItem.children).forEach(childElement => {
                if (childElement instanceof HTMLElement) {
                    total += childElement.offsetHeight;
                }
            });

            const blockItemHeight = blockItem.offsetHeight;
            if (total >= blockItemHeight) {
                Array.from(blockItem.parentElement?.children ?? []).forEach(child => {
                    if (child instanceof HTMLElement) {
                        child.style.height = total + "px";
                    }
                });
            }
        });
    },

    /**
     * Sets the height of all counter block items within the given counter block element to the maximum height of its children.
     *
     * @param {HTMLElement} counterblock - The counter block element to set the height of.
     * @return {void} This function does not return anything.
     */
    setHeight: (counterblock: HTMLElement): void => {
        let maxHeight = 0;
        const counterItems = counterblock.querySelectorAll(".counter-block-item");
        counterItems.forEach(elem => {
            if (elem instanceof HTMLElement) {
                maxHeight = Math.max(maxHeight, elem.offsetHeight);
            }
        });
        counterblock.querySelectorAll(".counter-block-item").forEach(elem => {
            if (elem instanceof HTMLElement) {
                elem.style.height = maxHeight + "px";
            }
        });
    },
    
    /**
     * Creates a new Counter instance for each HTMLDivElement with the class 'counter'
     * and binds the 'checkHeight' method of the current instance to the Counter instance.
     *
     * @return {void} This function does not return anything.
     */
    createCounter() {
        document.querySelectorAll<HTMLDivElement>('.counter').forEach((item: HTMLDivElement) => {
            new Counter(item, this.checkHeight.bind(this));
        });
    }
};

CounterTickerBlock.init();

export default CounterTickerBlock;
