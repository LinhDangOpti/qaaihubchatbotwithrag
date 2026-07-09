export enum BREAKPOINTS {
  DESKTOP = 1200,
  TABLET = 768,
}

export enum DEVICES {
  MOBILE = "mobile",
  DESKTOP = "desktop",
  TABLET = "tablet",
}

export const currentViewport = (): DEVICES => {
  if (window.innerWidth >= BREAKPOINTS.DESKTOP) return DEVICES.DESKTOP;

  if (window.innerWidth >= BREAKPOINTS.TABLET) return DEVICES.TABLET;

  return DEVICES.MOBILE;
};
