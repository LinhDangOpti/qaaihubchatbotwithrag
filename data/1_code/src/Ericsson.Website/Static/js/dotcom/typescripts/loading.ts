class Loading {
    loadingElement: HTMLDivElement;

    /**
     * Create a Loading overlay.
     * It creates a new div element, adds a class to it, sets its inner HTML, and sets its opacity and transition style.
     * The created div element is then assigned to the loadingElement property of the class.
     */
    constructor() {
        const loading = document.createElement('div');

        loading.classList.add('custom-loading-overlay');
        loading.innerHTML = this.getHTML();
        loading.style.opacity = '1';
        loading.style.transition = 'opacity 400ms';

        this.loadingElement = loading;
    }

    /**
     * Show the loading overlay.
     * It makes the loading element visible by setting its opacity to 1 and appending it to the body of the document.
     */
    show() {
        this.loadingElement.style.opacity = '1';
        document.body.appendChild(this.loadingElement);
    }

    /**
     * Hide the loading overlay.
     * It makes the loading element invisible by setting its opacity to 0.
     * It also removes the loading element from the document body after a delay of 400ms.
     */
    hide() {
        this.loadingElement.style.opacity = '0';

        setTimeout(() => {
            this.loadingElement.remove();
        }, 400);
    }

    /**
     * Get the HTML for the loading overlay.
     * This method returns a string of HTML that represents the loading overlay.
     * This HTML includes a div with various styles and a nested SVG element.
     * @return {string} The HTML string for the loading overlay.
     */
    getHTML() {
        return `<div class="loadingoverlay" style="box-sizing: border-box; position: fixed; display: flex; flex-flow: column; align-items: center; justify-content: space-around; background: rgba(255, 255, 255, 0.8); top: 0px; left: 0px; width: 100%; height: 100%; z-index: 999999; opacity: 1;transition: opacity 400ms"><div class="loadingoverlay_element" style="order: 1; box-sizing: border-box; overflow: visible; flex: 0 0 auto; display: flex; justify-content: center; align-items: center; animation-name: loadingoverlay_animation__rotate_right; animation-duration: 2000ms; animation-timing-function: linear; animation-iteration-count: infinite; width: 120px; height: 120px;"><svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1000 1000" style="width: 100%; height: 100%; fill: rgb(32, 32, 32);"><circle r="80" cx="500" cy="90" style="fill: rgb(32, 32, 32);"></circle><circle r="80" cx="500" cy="910" style="fill: rgb(32, 32, 32);"></circle><circle r="80" cx="90" cy="500" style="fill: rgb(32, 32, 32);"></circle><circle r="80" cx="910" cy="500" style="fill: rgb(32, 32, 32);"></circle><circle r="80" cx="212" cy="212" style="fill: rgb(32, 32, 32);"></circle><circle r="80" cx="788" cy="212" style="fill: rgb(32, 32, 32);"></circle><circle r="80" cx="212" cy="788" style="fill: rgb(32, 32, 32);"></circle><circle r="80" cx="788" cy="788" style="fill: rgb(32, 32, 32);"></circle></svg></div></div>`;
    }
}

const loading = new Loading();

export default Loading;
export { loading };
