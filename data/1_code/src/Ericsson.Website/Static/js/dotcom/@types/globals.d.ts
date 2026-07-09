import {
  KalturaPlayerJSPromiseResult,
} from '@dotcom/typescripts/helpers/load-script';
import { SsoConfiguration } from '@dotcom/typescripts/models/sso-configuration';
import { YoutubePlayerOptions } from './youtube-player';

declare global {
  interface Window {
    dataLayer: any[];
    gtag: (...args: any[]) => void;
    initAiWatermarkIcon: (containerSelector?: HTMLElement) => any;
    debounceInitAiWatermarkIcon:(containerSelector?: HTMLElement, delayTime?: number) => any;
    KalturaPlayer: any;
    __kalturaplayerdata: any;
    main_gtm_id: any
    localization: any
    Avaamo?: any;
    __cmp?: any;
    cmp_config_data: CmpConfigData;
    cmpmngr?: {
      dontshow?: number;
      cnf?: {
        dontShow?: string;
      };
      initDone?: boolean;
      notifyTCFChange: (tracking?: boolean) => void;
      pvFired?: boolean;
    };
    chatBotConfigs?: {
      type: string;
      url: string;
    };
    isConsentManagerLoaded?: boolean;
    isConsentLoadFailed?: boolean;
    startLoadBundle?: Date;
    Hls?: any;
    turnstile?: {
      reset: (id: string) => void;
    }
    $$epiforms?: any;
    optimizedLoadForPoorDevice: () => boolean;
    cbResDebounceDelay?: number;
    cbResTimeout?: number;
    cbAcceptEventSet?: number;
    lazyLoadModules: { [key: string]: {
      moduleHandler?: () => void;
    } };
    MktoForms2?: any;
    journey?: {
      hash?: string;
      sectionLoaded?: string;
    },
    contentTopic?: string;
    currentSection?: string;
    targetUrl?: string;
    define?: {
      amd?: any;
    };
    loadJsByOrder?: Promise<KalturaPlayerJSPromiseResult>;
      ssoConfiguration: SsoConfiguration;
    lgLicense?: string;
    YT?: {
      Player?: (element: HTMLElement, options: YoutubePlayerOptions) => void;
    };
    onYouTubeIframeAPIReady?: () => void;
    youTubeIframeAPIReady?: boolean;
  }
  
  interface Array<T> {
    equals: (array: any[]) => boolean;
  }

  interface String {
    replaceStringAll?: (search: string, replacement: string) => string;
  }
}

declare class CmpConfigData {
    purposes: Array<{
        nt: string;
        dt: string;
    }>
}