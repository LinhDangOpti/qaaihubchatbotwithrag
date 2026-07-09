import KalturaPlayerGTMPlugin from "../kaltura-gtm-plugin";
import { getServerUIConf } from "./video-helpers";

export interface PlayerConfigModel {
  targetId: string;
  provider: {
    partnerId: string | undefined;
    uiConfId: string | undefined;
  };
  ui: {
    css: string;
  };
  plugins?: {
    [key: string]: any;
  };
}

export type PluginType = "GTMPlugin";

class PlayerBase {
  kalturaPlayer?: any;
  config: PlayerConfigModel;
  entryId: string;

  constructor(config, entryId) {
    this.config = config;
    this.entryId = entryId;
  }

  run() {
    this.kalturaPlayer = window.KalturaPlayer.setup(this.config);

    this.kalturaPlayer.loadMedia({ entryId: this.entryId });
  }

  registryCustomPlugin(pluginName: PluginType) {
    switch (pluginName) {
      case "GTMPlugin":
        window.KalturaPlayer?.registerPlugin(
          "GTMPlugin",
          KalturaPlayerGTMPlugin()
        );
        this.config = this.addConfigForCustomPlugin(pluginName);
        break;
      default:
        break;
    }
  }

  addConfigForCustomPlugin(pluginName: PluginType) {
    const serverUIConf = getServerUIConf();

    switch (pluginName) {
      case "GTMPlugin":
        return {
          ...this.config,
          plugins: {
            ...this.config.plugins,
            GTMPlugin: {
              ...serverUIConf.plugins.googleTagManager,
              containerId: window.main_gtm_id,
              type: "video",
            },
            googleTagManager: {
              disable: true,
            },
          },
        };
      default:
        return this.config;
    }
  }
}

export default PlayerBase;
