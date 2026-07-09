import BasePortalFeedManager from "./base-portal-feed-manager";
import PersistenceObject from "./helpers/persistence-object";
import { GET_ACCOUNT_INFO_API, SET_ACCOUNT_INFO_API, SIGN_OUT_PATH, UPDATE_ECD_NOP_ID_API, USER_PROFILE_API } from "./helpers/apiEndpoints";
import MyUserProfileManagerHelper from "./helpers/my-user-profile-manager-helper";

const myUserProfileManager = new MyUserProfileManagerHelper({
    accountDropdownId: 'account-dropdown',
    updateEcdNopIdUrl: UPDATE_ECD_NOP_ID_API,
    setAccountInfoUrl: SET_ACCOUNT_INFO_API,
    profileDataStorageSuffix: '_profileData',
    persistenceObject: new PersistenceObject({
        passPhrase: "User Profile Manager"
    }),
    userSignumSuffix: "_userSignum",
    signOutButtonSelector: '#btnSignout',
    signOutPath: SIGN_OUT_PATH,
    selfAreaSelector: '.eds-account-menu-in',
    userProfileManager: new BasePortalFeedManager,
    feedUrl: USER_PROFILE_API,
    accountInfoUrl: GET_ACCOUNT_INFO_API,
    contentAreaSelector: ".feed-data",
    notificationAccountCookieSuffix: '_notificationAccountId',
});

myUserProfileManager.init();

export { myUserProfileManager };
