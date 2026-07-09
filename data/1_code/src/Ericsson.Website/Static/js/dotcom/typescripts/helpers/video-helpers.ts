export const VIDEO_DIALOG = "video-dialog";

export const generateShareUrl = (entryId: string) => {
  const urlParams = new URLSearchParams(window.location.search);

  urlParams.set(VIDEO_DIALOG, `${entryId}`);

  return encodeURIComponent(
    `${window.location.origin}${window.location.pathname}?${urlParams}${window.location.hash}`
  );
};

export const getHashVersion = () => {
  const buildVersion = document
    .querySelector('[name="e.buildversion"]')
    ?.getAttribute("content");
  const randomNumber = Math.ceil(Math.random() * 100000).toString();

  return buildVersion || randomNumber;
};

export const getServerUIConf = () => {
  return window.__kalturaplayerdata || {};
};
