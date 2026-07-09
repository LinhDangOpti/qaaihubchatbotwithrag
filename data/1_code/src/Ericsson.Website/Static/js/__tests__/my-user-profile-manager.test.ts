import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import PersistenceObject from '@dotcom/typescripts/helpers/persistence-object';
import BasePortalFeedManager from '@dotcom/typescripts/base-portal-feed-manager';
import MyUserProfileManagerHelper from '@dotcom/typescripts/helpers/my-user-profile-manager-helper';

// Mock for the userProfileManager dependency
const fakeUserProfileManager = {
  triggerAjax: vi.fn(),
  preRenderDataCheck: vi.fn(),
  feedUrl: '',
  contentAreaSelector: '',
  selfAreaSelector: '',
};

// Mock for the persistence object
const fakePersistenceObject = {
  get: vi.fn(),
  set: vi.fn(),
  remove: vi.fn(),
};

describe('MyUserProfileManager', () => {
  let instance: MyUserProfileManagerHelper;

  beforeEach(() => {
    // Set up a mock DOM
    document.body.innerHTML = `
      <div class="eds-account-menu-in" data-username="testUser" data-updated-nopid-cookie-name="testCookie"></div>
      <button id="btnSignout"></button>
    `;

    // Mock the global fetch function to avoid real network calls
    global.fetch = vi.fn().mockResolvedValue({
      json: () => Promise.resolve({}),
    });

    // Instantiate MyUserProfileManager with sample configuration
    instance = new MyUserProfileManagerHelper({
      accountDropdownId: 'account-dropdown',
      updateEcdNopIdUrl: '/updateEcdNopId',
      setAccountInfoUrl: '/setAccountInfo',
      profileDataStorageSuffix: '_profileData',
      persistenceObject: fakePersistenceObject as unknown as PersistenceObject,
      userSignumSuffix: '_userSignum',
      signOutButtonSelector: '#btnSignout',
      signOutPath: '/logout',
      selfAreaSelector: '.eds-account-menu-in',
      userProfileManager: fakeUserProfileManager as unknown as BasePortalFeedManager,
      feedUrl: '/profileFeed',
      accountInfoUrl: '/accountInfo',
      contentAreaSelector: '.feed-data',
      notificationAccountCookieSuffix: '_notificationAccountId',
    });
  });

  afterEach(() => {
    // Restore mocks after each test
    vi.restoreAllMocks();
  });

  it('calls initUserProfileManager and fetchAccountInfoUrl inside init()', async () => {
    const initUserProfileManagerSpy = vi.spyOn(instance, 'initUserProfileManager');
    const fetchAccountInfoUrlSpy = vi.spyOn(instance, 'fetchAccountInfoUrl');

    instance.init();

    expect(initUserProfileManagerSpy).toHaveBeenCalled();
    expect(fetchAccountInfoUrlSpy).toHaveBeenCalled();
  });

  it('fetchAccountInfoUrl() should handle fetch response and populate accId correctly', async () => {
    // Mock fetch response
    (global.fetch as any).mockResolvedValueOnce({
      json: () =>
        Promise.resolve({
          Result: true,
          Data: {
            CustomerProfile: {
              AccountId: '12345'
            }
          }
        }),
    });

    // Mock persistenceObject to simulate no profile data stored
    fakePersistenceObject.get.mockReturnValueOnce(null);

    await instance.fetchAccountInfoUrl();

    // Verify fetch call URL
    expect(fetch).toHaveBeenCalledWith('/accountInfo');

    // Without stored profile data, triggerAjax should be called
    expect(fakeUserProfileManager.triggerAjax).toHaveBeenCalled();

    // Check that accId is assigned correctly from the response
    expect(instance.accId).toBe('12345');
  });

  it('renderContent() should handle multiple accounts by showing the modal', () => {
    const multipleAccounts = [
      { accountID: 1, loginId: 'nop1', account: 'Account1', roleType: 'User' },
      { accountID: 2, loginId: 'nop2', account: 'Account2', roleType: 'EA' },
    ];

    const setSpy = vi.spyOn(fakePersistenceObject, 'set');

    // Append a modal trigger element to the DOM
    document.body.innerHTML += `<a class="modal__open" data-modal="modalSwitchAccount"></a>`;
    document.body.innerHTML += `<div id="modalSwitchAccount" data-ineditmode="False"></div>`;

    const modal = document.querySelector<HTMLElement>('a.modal__open');
    const modalOpenSpy = vi.fn();

    if (modal) {
      modal.click = modalOpenSpy;
    }

    instance.renderContent({ Result: true, Data: multipleAccounts });

    // Verify profile data was stored
    expect(setSpy).toHaveBeenCalledWith('_profileData', multipleAccounts);
    
    // Verify the modal was triggered
    expect(modalOpenSpy).toHaveBeenCalled();
  });

  it('renderContent() should handle a single account by setting accId and calling setAccountId', () => {
    const singleAccount = [
      { accountID: '123', loginId: 'nop123', account: 'Account123', roleType: 'User' },
    ];

    const setSpy = vi.spyOn(fakePersistenceObject, 'set');
    const setAccountIdSpy = vi.spyOn(instance, 'setAccountId');

    instance.renderContent({ Result: true, Data: singleAccount });

    // Verify that the single account data was stored
    expect(setSpy).toHaveBeenCalledWith('_profileData', singleAccount);

    // Verify that accId is updated to "123"
    expect(instance.accId).toBe('123');

    // Verify that setAccountId is called with true
    expect(setAccountIdSpy).toHaveBeenCalledWith();
  });

  it('purgeAccountListLocalStorage() should remove profile data from localStorage', () => {
    localStorage.setItem('_userSignum', 'test-user');
    localStorage.setItem('_profileData', 'test-profile');

    instance.purgeAccountListLocalStorage();

    expect(localStorage.getItem('_userSignum')).toBeNull();
    expect(localStorage.getItem('_profileData')).toBeNull();
  });

  it('setupEvents() should register sign-out event and remove keys from localStorage', async () => {
    const removeItemSpy = vi.spyOn(localStorage, 'removeItem');

    instance.init();

    const signOutButton = document.querySelector<HTMLElement>('#btnSignout');
    const test = vi.fn();

    signOutButton?.addEventListener('click', () => {test()});

    if (signOutButton) {
      signOutButton.click();
    }

    // Verify that localStorage keys were removed upon sign-out
    expect(test).toBeCalled();
    expect(removeItemSpy).toHaveBeenCalledWith('_userSignum');
    expect(removeItemSpy).toHaveBeenCalledWith('_profileData');
  });
});