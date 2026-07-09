import { getCookieByName } from "./parseCookie";
import appListManager from "../application-list-manager";
import BasePortalFeedManager from "../base-portal-feed-manager";
import PersistenceObject from "./persistence-object";
import * as myCommunitiesManager from "../mycommunitites-feed-manager";

export interface MyUserProfileManagerConfigModel {
    accountDropdownId: string;
    updateEcdNopIdUrl: string;
    setAccountInfoUrl: string;
    profileDataStorageSuffix: string;
    persistenceObject: PersistenceObject;
    userSignumSuffix: string;
    signOutButtonSelector: string;
    signOutPath: string;
    selfAreaSelector: string;
    userProfileManager: BasePortalFeedManager;
    feedUrl: string;
    accountInfoUrl: string;
    contentAreaSelector: string;
    notificationAccountCookieSuffix: string;
}

class MyUserProfileManagerHelper {
    accountDropdownId: string;
    updateEcdNopIdUrl: string;
    nopId?: string;
    accId?: string;
    setAccountInfoUrl: string;
    updatedNopIdCookieName?: string;
    profileDataStorageSuffix: string;
    persistenceObject: PersistenceObject;
    userSignumSuffix: string;
    signOutButtonSelector: string;
    signOutPath: string;
    userName?: string;
    selfAreaSelector: string;
    userProfileManager: BasePortalFeedManager;
    feedUrl: string;
    accountInfoUrl: string;
    contentAreaSelector: string;
    notificationAccountCookieSuffix: string;

    constructor({
        accountDropdownId,
        updateEcdNopIdUrl,
        setAccountInfoUrl,
        profileDataStorageSuffix,
        persistenceObject,
        userSignumSuffix,
        signOutButtonSelector,
        signOutPath,
        selfAreaSelector,
        userProfileManager,
        feedUrl,
        accountInfoUrl,
        contentAreaSelector,
        notificationAccountCookieSuffix
    }: MyUserProfileManagerConfigModel) {
        this.accountDropdownId = accountDropdownId;
        this.updateEcdNopIdUrl = updateEcdNopIdUrl;
        this.setAccountInfoUrl = setAccountInfoUrl;
        this.profileDataStorageSuffix = profileDataStorageSuffix;
        this.persistenceObject = persistenceObject;
        this.userSignumSuffix = userSignumSuffix;
        this.signOutButtonSelector = signOutButtonSelector;
        this.signOutPath = signOutPath;
        this.selfAreaSelector = selfAreaSelector;
        this.userName =  document.querySelector<HTMLElement>(this.selfAreaSelector)?.dataset.username;
        this.updatedNopIdCookieName = document.querySelector<HTMLElement>(this.selfAreaSelector)?.dataset.updatedNopidCookieName;
        this.userProfileManager = userProfileManager;
        this.feedUrl = feedUrl;
        this.accountInfoUrl = accountInfoUrl;
        this.contentAreaSelector = contentAreaSelector;
        this.notificationAccountCookieSuffix = notificationAccountCookieSuffix;
    }

    /**
     * Initializes the user profile manager and fetches the account information URL.
     *
     * This function calls the `initUserProfileManager` method to initialize the user profile manager
     * and then calls the `fetchAccountInfoUrl` method to fetch the account information URL.
     *
     * @return {void} This function does not return anything.
     */
    init() {
        this.initUserProfileManager();
        this.fetchAccountInfoUrl();
    }

    /**
     * Fetches the account information URL and performs subsequent actions based on the response.
     *
     * This function sends a GET request to the `accountInfoUrl` property and retrieves the response.
     * It then parses the response as JSON and checks if the `Result` and `Data` properties exist.
     * If they do, it assigns the `AccountId` from `CustomerProfile` to the `accId` property.
     * 
     * After that, it checks if profile data is present in local storage. If not, it triggers an AJAX request
     * using the `userProfileManager`. If profile data exists, it renders the content using the `renderContent`
     * method.
     *
     * If an `accId` is present and not empty, it creates a new instance of `BasePortalFeedManager` and sets
     * its `feedUrl`, `selfAreaSelector`, and `preRenderDataCheck` properties. It then triggers an AJAX request
     * using the `triggerAjax` method, passing an object with the `accountId` property set to the `accId`.
     *
     * If any errors occur during the process, they are logged to the console.
     *
     * @return {void} This function does not return anything.
     */
    fetchAccountInfoUrl() {
        return fetch(this.accountInfoUrl)
        .then(response => response.json())
        .then(data => {
            if (data.Result && data.Data) {
                this.accId = data.Data.CustomerProfile.AccountId;
            }
        })
        .then(() => {
            // Check if profile data is in local storage                    
            const profileData = this.persistenceObject.get(this.profileDataStorageSuffix);

            if (!profileData) {
                this.userProfileManager.triggerAjax();
            } else {
                this.renderContent({ Result: true, Data: profileData });
            }

            if (this.accId && this.accId !== '') {
                const notificationFeedManager = new BasePortalFeedManager();

                notificationFeedManager.feedUrl = "/api/portal/notificationsFeed";
                notificationFeedManager.selfAreaSelector = this.selfAreaSelector;
                notificationFeedManager.preRenderDataCheck = (_, data) => {
                    return this.showNotifications(data)
                };

                const input = { accountId: this.accId };
                notificationFeedManager.triggerAjax(input);
            }
        })
        .catch(e => {
            console.log('Error' + e);
        });
    }

    /**
     * Initializes the user profile manager by setting the necessary properties and event handlers.
     *
     * This function sets the `feedUrl`, `contentAreaSelector`, `selfAreaSelector`, and `preRenderDataCheck` properties 
     * of the `userProfileManager` object. It also sets up the events for the user profile manager.
     *
     * @return {void} This function does not return anything.
     */
    initUserProfileManager() {
        this.userProfileManager.feedUrl = this.feedUrl;
        this.userProfileManager.contentAreaSelector = this.contentAreaSelector;
        this.userProfileManager.selfAreaSelector = this.selfAreaSelector;
        this.userProfileManager.preRenderDataCheck = (_, data) => {
            return this.renderContent(data);
        };

        this.setupEvents();
    }

    /**
     * Sets the account ID for the user profile manager.
     *
     * @param {boolean} [updateOnlyEcdNopId] - Optional flag to update only the ECD NOP ID.
     * @return {Promise<void>[]} An array of promises that resolve when the account ID is set.
     */
    setAccountId(updateOnlyEcdNopId?: boolean) {
        if (updateOnlyEcdNopId !== undefined) {
            const updatedNopId = this.updatedNopIdCookieName && getCookieByName(this.updatedNopIdCookieName);

            if (this.nopId !== updatedNopId) {
                return [this.fetchUpdateEcdNopId()];
            } else {
                return [];
            }
        }

        const portalAccounts = this.persistenceObject.get(this.profileDataStorageSuffix);

        const activePortal = Array.isArray(portalAccounts) && portalAccounts?.filter((account) => { return account.accountID.toString() === this.accId; }).pop();
        const activePortalName = activePortal ? activePortal.account : null;

        return [this.fetchUpdateEcdNopId(), this.setAccountInfo(activePortalName, activePortal ? activePortal.productManuals : null)];
    }

    /**
     * Fetches the updated NOPID from the server and logs the success or error.
     *
     * @return {Promise<void>} A promise that resolves when the fetch is complete.
     */
    fetchUpdateEcdNopId() {
        return fetch(`${this.updateEcdNopIdUrl}?nopId=${this.nopId}`)
        .then(res => res.json())
        .then(() => {
        })
        .catch((e) => {
            console.log('Error' + e);
        })
    }

    /**
     * Fetches and sets the account information.
     *
     * @param {string} activePortalName - The name of the active portal.
     * @param {string} [productManuals] - Optional product manuals.
     */
    setAccountInfo(activePortalName: string, productManuals?: string) {
        const formData = new FormData();

        formData.append("accountId", this.accId || "");
        formData.append("portalAccountName", activePortalName || "");
        formData.append("nopId", this.nopId || "");
        formData.append("productManuals", productManuals || "");

        return fetch(`${this.setAccountInfoUrl}`, {
            method: "POST",
            body: formData
        })
        .then(res => res.json())
        .then(() => {
        })
        .catch((e) => {
            console.log('Error' + e);
        })
    }

    /**
     * Removes the user signum suffix and profile data storage suffix from the local storage.
     *
     * This function purges the local storage by removing the user signum suffix and the profile data storage suffix.
     * The user signum suffix is stored under the key `this.userSignumSuffix` and the profile data storage suffix is stored under the key `this.profileDataStorageSuffix`.
     *
     * @return {void} This function does not return anything.
     */
    purgeAccountListLocalStorage() {
        localStorage.removeItem(this.userSignumSuffix);
        localStorage.removeItem(this.profileDataStorageSuffix);
    }

    /**
     * Sets up the necessary event listeners for the my-ericsson login page.
     * If the user is not accessing the login page, it clears the account list from local storage.
     * It also sets a cookie to indicate that the user has accessed the my-ericsson page.
     * Additionally, it adds an event listener to the sign out button to clear local storage and redirect to the sign out path.
     * Lastly, it checks if the logged in signum on the browser is not the current signum, and if so, it clears the local storage to refresh the data for the new account.
     */
    setupEvents() {
        const cookieSignInKey = "is-access-my-ericsson";
        const isAccessLoginPage = getCookieByName(cookieSignInKey);

        if (isAccessLoginPage == "false") {
            // when new login is executed, clear account list of local storage
            this.purgeAccountListLocalStorage();

            const expiredDate = new Date();
            const expires = "expires=" + expiredDate.toUTCString();

            // remove when login to my ericsson
            document.cookie = `${cookieSignInKey}=true` + ";" + expires + ";path=/";
        }

        document.querySelectorAll<HTMLElement>(this.signOutButtonSelector).forEach(item => {
            item.addEventListener('click', () => {
                // Clear local storage before redirect to signout path.
                localStorage.removeItem(this.userSignumSuffix);
                localStorage.removeItem(this.profileDataStorageSuffix);
                window.location.href = this.signOutPath;
            });
        });

        // Verify if logged signum on browser is not current signum, delete the local storage to refresh data for new account.
        const identifier = this.persistenceObject.get(this.userSignumSuffix);
        if (identifier !== this.userName) {
            localStorage.removeItem(this.userSignumSuffix);
            localStorage.removeItem(this.profileDataStorageSuffix);
        }
    }

    /**
     * Renders the content based on the response received. If the response is successful and contains data,
     * it stores the data in the persistence object and fills the accounts. If the data contains multiple accounts,
     * it shows the "select account" modal and stores the selected value. If the data contains a single account,
     * it sets the account ID and NOP ID, updates the persistence object, and shows the profile information.
     *
     * @param {Object} response - The response object containing the result and data.
     * @return {boolean} Returns false.
     */
    renderContent(response) {
        if (response.Result && response.Data) {
            this.persistenceObject.set(this.profileDataStorageSuffix, response.Data);
            this.fillAccounts();

            // multi account then show "select account" modal, store the selected value
            const btnShowModal = document.querySelector<HTMLElement>('a.modal__open[data-modal="modalSwitchAccount"]');

            if (response.Data.length > 1) {
                if (!this.accId || this.accId === "0") {
                    // Check if the site is in edit mode before showing modal dialog.
                    if (document.querySelector<HTMLElement>('#modalSwitchAccount')?.dataset.ineditmode === "False") {
                        btnShowModal && btnShowModal.click();
                    }
                } else {
                    this.showProfileInfo(this.accId, false);
                }
            }
            else {
                const accId = "" + response.Data[0].accountID;
                const nopId = "" + response.Data[0].loginId;

                this.persistenceObject.set(this.userSignumSuffix, this.userName);

                if (this.accId !== accId) {
                    this.accId = accId;
                    this.nopId = nopId;
                    this.setAccountId();
                } else {
                    this.nopId = nopId;
                    this.setAccountId(true);
                }

                this.showProfileInfo(accId, true);

                btnShowModal && btnShowModal.classList.add("hidden");
            }
        }

        return false;
    }

    /**
     * Shows the profile information based on the provided account ID.
     *
     * @param {string} accId - The account ID.
     * @param {boolean} nopIdSet - Indicates if the NOP ID has been set.
     * @return {void}
     */
    showProfileInfo(accId, nopIdSet) {
        const profileData = this.persistenceObject.get(this.profileDataStorageSuffix);

        if (!profileData) {
            return;
        }

        const intId = parseInt(accId);

        // Load the user's customized application list
        appListManager.triggerAjax(`${intId}`);

        // Update see all links on my communities block with selected account ID
        if (document.querySelectorAll(".communities-feed").length) {
            myCommunitiesManager.triggerAjax();
            myCommunitiesManager.updateLinks(intId);
        }

        let info = Array.isArray(profileData) && profileData.find(function (objProfile) {
            if (objProfile.accountID === intId) return true;
        });

        // In case account Id no longer exist in the profile data, fallback to first available account.
        if (info === null || info === undefined) {
            this.accId = profileData[0].accountID + "";
            info = profileData[0];

            this.setAccountId();
        } else {
            if (this.nopId === null || this.nopId === undefined) {
                const nopId = "" + info.loginId;

                this.nopId = nopId;
            }

            // Indicate that update nopId hasn't been called.
            if (nopIdSet !== undefined && !nopIdSet) {
                this.setAccountId(true);
            }
        }
``
        //display account reports url if customer has an access as Admin in any of the portal he/she belongs to
        const adminProfile = Array.isArray(profileData) && profileData.find(function (objProfile) {
            if (objProfile.roleType === 'EA') return true;
        });

        if (adminProfile !== undefined) {
            const accountReport = document.querySelector<HTMLElement>(this.selfAreaSelector)?.querySelectorAll<HTMLElement>('#account-reportlink-container');

            accountReport?.forEach((item) => {
                item.classList.remove('hidden');
            });
        }

        const phd = document.querySelector<HTMLElement>(this.selfAreaSelector)?.querySelectorAll<HTMLElement>('#account-company');

        phd?.forEach(item => {
            item.innerHTML = info.account;
        });
    }

    /**
     * Fills the user accounts based on the profile data received, and handles account selection actions.
     *
     * @return {void} No return value
     */
    fillAccounts() {
        const profileData = this.persistenceObject.get(this.profileDataStorageSuffix);

        if (!profileData || profileData.length < 2) return;

        const btnShowModal = document.querySelector('a.modal__open[data-modal="modalSwitchAccount"]');

        btnShowModal && btnShowModal.classList.remove('hidden');

        const accId = this.accId && parseInt(this.accId);
        const accDropdown = document.querySelector<HTMLSelectElement>(`#${this.accountDropdownId}`);

        Array.isArray(profileData) && profileData.forEach(function (item) {
            const option = new Option(item.account, item.accountID, accId === item.accountID, accId === item.accountID);

            accDropdown?.appendChild(option);
        });

        const accBtn = document.getElementById('select-account');

        accBtn?.addEventListener('click', (evt) => {
            if (accDropdown?.value !== "0") {
                this.persistenceObject.set(this.userSignumSuffix, this.userName);

                const account = Array.isArray(profileData) && profileData.find((objProfile) => {
                    if (objProfile.accountID === parseInt(accDropdown?.value || "0")) return true;
                });

                this.accId = accDropdown?.value + "";

                if (account !== null) {
                    this.nopId = account.loginId;
                }

                Promise.all(this.setAccountId()).then(() => {
                    window.location.reload();
                });
            } else {
                evt.preventDefault();
            }
        });
    }

    /**
     * Updates the notifications section of the page based on the provided response.
     *
     * @param {Object} response - The response object containing the notification data.
     * @return {boolean} Returns false.
     */
    showNotifications(response) {
        if (response.Result && response.Data) {
            const info = response.Data;
            let phd = document.querySelector<HTMLElement>(this.selfAreaSelector)?.querySelectorAll<HTMLElement>('#account-notificationslink');

            phd?.forEach(item => {
                item.setAttribute('href', info.notificationURL)
            });

            const remain = info.countTotalMessage - info.countReadMessage;

            phd = document.querySelector<HTMLElement>(this.selfAreaSelector)?.querySelectorAll<HTMLElement>('#account-notificationcount');

            phd?.forEach(item => {
                item.innerHTML = `${remain}`;

                if (remain > 0) {
                    item.style.display = "block";

                    document.querySelectorAll<HTMLElement>('#icon--notify').forEach(child => {
                        child.style.display = "block";
                    });
                }
            });
        }

        return false;
    }
}

export default MyUserProfileManagerHelper;
