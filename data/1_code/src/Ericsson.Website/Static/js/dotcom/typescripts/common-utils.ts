const CommonUtils = {
    /**
     * Retrieves the value of a cookie with the given name.
     *
     * @param {string} cname - The name of the cookie.
     * @return {string | null} - The value of the cookie, or null if the cookie does not exist.
     */
    getCookie(cname: string) {
        const name = cname + "=";
        const ca = document.cookie.split(';');

        for (let i = 0; i < ca.length; i++) {
            let c = ca[i];
            while (c.charAt(0) == ' ') {
                c = c.substring(1);
            }
            if (c.indexOf(name) == 0) {
                return c.substring(name.length, c.length);
            }
        }
        return null;
    },

    /**
     * Sets a cookie with the given name and value, and an optional expiration time in days.
     *
     * @param {string} cname - The name of the cookie.
     * @param {string} cvalue - The value of the cookie.
     * @param {number} [exdays] - The number of days until the cookie expires. If not provided, the cookie will expire at the end of the session.
     * @return {void} This function does not return anything.
     */
    setCookie(cname: string, cvalue: string, exdays?: number): void {
        if (exdays !== undefined) {
            const d = new Date();
            d.setTime(d.getTime() + (exdays * 24 * 60 * 60 * 1000));

            const expires = "expires=" + d.toUTCString();
            document.cookie = cname + "=" + cvalue + ";" + expires + ";path=/";

        } else {
            document.cookie = cname + "=" + cvalue + ";path=/;";
        }
    },

    /**
     * Deletes a cookie by setting its expiration to a past date.
     *
     * @param {string} cname - The name of the cookie to delete.
     * @return {void} This function does not return anything.
     */
    deleteCookie(cname: string): void {
        document.cookie = `${cname}=; expires=Thu, 01 Jan 1970 00:00:01 GMT;path=/;`;
    },
    
    /**
     * Returns a debounced version of the given function that will delay its execution until after wait milliseconds have elapsed since the last time it was invoked.
     * The returned function will cancel any pending invocations of the original function and delay its execution until the wait period has elapsed.
     *
     * @param {Function} func - The function to debounce.
     * @param {number} wait - The number of milliseconds to delay.
     * @param {boolean} [immediate] - If true, the function will be invoked immediately and any pending invocations will be canceled. Defaults to false.
     * @return {(...args: any[]) => void} - A debounced version of the given function.
     */
    debounce(func: Function, wait: number, immediate?: boolean): (...args: any[]) => void {
        let timeout: any;

        return function(this: any, ...args: any[]) {
            const context = this;

            const later = () => {
                timeout = undefined;
                if (!immediate) func.apply(context, args);
            };

            const callNow = immediate && !timeout;
            clearTimeout(timeout);
            timeout = setTimeout(later, wait);

            if (callNow) func.apply(context, args);
        };
    },
    
    /**
     * Retrieves the user's market from a cookie.
     *
     * @return {string} The user's market.
     */
    getUserMarket() {
        var userMarket = this.getCookie("UserMarket");
        return userMarket;
    },
}

export default CommonUtils;