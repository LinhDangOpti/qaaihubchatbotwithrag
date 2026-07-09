import Accordion from "@eds-modules/accordion.js";

const getNotifications = async (_self) => {
  const input = { accountId: _self.accId };
  if (input.accountId !== "" && input.accountId) {
    _self.triggerAjax = () => {
      const ajaxOptions = {
        url: _self.feedUrl + "?accountId=" + input.accountId
      };

      return fetch(ajaxOptions.url)
      .then((response) => response.json())
      .then(data => {
        if (data.Result && data.Data) {
          const orderedNotifications = data.Data.lstNotifications && data.Data.lstNotifications.sort(
            (o) => (!o.isRead ? -1 : 1)
          );
          const displayData = {
            Data: orderedNotifications && orderedNotifications.slice(0, 5),
          };

          if (orderedNotifications && orderedNotifications.length > 5) {
            const seeAllBtn = document.querySelector<HTMLElement>(_self.selfAreaSelector)?.querySelectorAll<HTMLElement>(
              _self.seeAllButtonSelector
            );

            seeAllBtn?.forEach((item) => {
              item.classList.remove("hidden");

              const linkTag = item.querySelectorAll<HTMLAnchorElement>("a");

              linkTag.forEach(child => {
                child.href = data.Data.notificationURL;
              });
            });
          }

          let htmlContent = _self.compiledTemplate(displayData);
          const contentPlaceholder = document.querySelector<HTMLElement>(_self.selfAreaSelector)?.querySelectorAll<HTMLElement>(
            _self.contentAreaSelector
          );

          contentPlaceholder?.forEach((item) => {
            if (orderedNotifications.length === 0) {
              htmlContent =
                "<p>You are up to date - you have no active notifications.</p>";
            }

            item.innerHTML = htmlContent;
          });

          contentPlaceholder && contentPlaceholder[0] && Accordion.init(contentPlaceholder[0]);

          document.querySelectorAll<HTMLElement>(".accordion-item").forEach(item => {
            item.addEventListener(
              "click",
              (e: any) => {
                if(!e.data) {
                  e.data = {};
                }

                e.data.man = _self;

                accordionOnClickHandler(e);
              }
            )
          });
        } else {
          showNoResult(_self);
        }
      })
      .catch(e => {
        console.log("Error" + e);

        const failureMessage = document.querySelector<HTMLElement>(_self.selfAreaSelector)?.querySelectorAll<HTMLElement>(
          _self.failureMessageSelector
        );

        failureMessage?.forEach((item) => {
          item.classList.remove("hidden");
        });
      })
      .finally(() => {
        turnOffPreloader(_self);
      });
    };
    return _self.triggerAjax();
  }
};

const turnOffPreloader = (_self) => {
  const preloaderDiv = document.querySelector<HTMLElement>(_self.selfAreaSelector)?.querySelectorAll<HTMLElement>(
      _self.preLoaderDivSelector
  );

  preloaderDiv?.forEach((item) => {
    item.classList.add("hidden");
  });
}

const showNoResult = (_self) => {
  const noResultArea = document.querySelector<HTMLElement>(_self.selfAreaSelector)?.querySelectorAll<HTMLElement>(_self.noResultSelector);

  noResultArea?.forEach((item) => {
    item.classList.remove("hidden");
  });
};

const checkNotificationReadAll = () => {
  const accordionItems = document.querySelectorAll(".accordion-item");
  let isReadFalseFound = false;

  accordionItems.forEach((item) => {
    const isRead = item.getAttribute("data-isread");

    if (isRead === "false") {
      isReadFalseFound = true;
      return;
    }
  });

  return isReadFalseFound;
};

const updateNotificationCount = () => {
  const notificationCount = document.getElementById("account-notificationcount");
  const accordionItems = document.querySelectorAll('.accordion-item[data-isread="false"]');
  const itemCount = accordionItems.length;
  if(notificationCount) {
    if(itemCount > 0) {
      notificationCount.innerHTML = itemCount.toString();
    } else {
      notificationCount.style.display = "none";
    }
  }
};

const accordionOnClickHandler = (e) => {
  const man = e.data.man;
  const isRead = e.currentTarget.dataset.isread === "true";
  const input = {
    bulletinId: e.currentTarget.dataset.id,
    accountId: man.accId,
  };
  man.feedUrl = man.readNotificationsUrl;
  man.triggerAjax = () => {
    const ajaxOptions = {
      url: man.feedUrl,
      method: "POST",
      body: JSON.stringify(input),
      headers: {
        "Content-Type": "application/json; charset=utf-8",
      }
    };

    fetch(ajaxOptions.url, ajaxOptions)
    .then(res => res.json())
    .then(data => {
      if (data.Result) {
        if (data.Data && data.Data.success === "true") {
          const currentTarget = e.currentTarget as HTMLElement;

          currentTarget.setAttribute("data-isread", "true");
          currentTarget.querySelectorAll<HTMLElement>(".icon").forEach(child => {
            child.remove();
          });

          const isRead = checkNotificationReadAll();

          if(!isRead) document.querySelectorAll<HTMLElement>("#icon--notify").forEach(child => {
            child.style.display = "none";
          });
          
          updateNotificationCount();
        }
      }
    })
    .catch((e) => {
      console.log("Error" + e);
    });
  };
  if (!isRead) {
    man.triggerAjax();
  }
};

const fetchAndRenderData = (notificationManager, accountAjaxRequest) => {
  return fetch(accountAjaxRequest.url)
  .then(res => res.json())
  .then(data => {
    if (data.Result && data.Data) {
      notificationManager.accId = data.Data.CustomerProfile.AccountId;
    }
  })
  .catch(e => {
    console.log("Error" + e);
  })
  .then(() => {
    return getNotifications(notificationManager);
  });
};

export { fetchAndRenderData };
