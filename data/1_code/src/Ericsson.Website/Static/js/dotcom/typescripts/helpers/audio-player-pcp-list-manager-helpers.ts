import { loadKalturaPlayerJs } from "./load-script";
import { getHashVersion } from "./video-helpers";
import AudioPlayerPcpItemManagerHelpers from "./audio-player-pcp-item-manager-helpers";
import { PlayerConfigModel } from "./player-base";

class AudioPlayerPcpListManagerHelpers {
  pcpPlayerElement: NodeListOf<HTMLElement>;
  kalturaPlayer: any;
  player?: AudioPlayerPcpItemManagerHelpers;

  constructor(selector: string) {
    this.pcpPlayerElement = document.querySelectorAll<HTMLElement>(selector);
  }

  init() {
    this.pcpPlayerElement.forEach((element) => {
      const partnerId = element.dataset.partnerId;
      const uiConfId = element.dataset.uiConfId;
      const entryId = element.dataset.entryId;
      const additionalScript = element.dataset.additionalScript;
      const id = element.id;

      if (additionalScript && entryId) {
        loadKalturaPlayerJs(additionalScript, true, "text/javascript")
          .then(() => {
            const config: PlayerConfigModel = {
              targetId: id,
              provider: {
                partnerId: partnerId,
                uiConfId: uiConfId,
              },
              ui: {
                css: `${
                  window.location.origin
                }/static/styles/audio-player-pcp.css?${getHashVersion()}`,
              },
            };

            this.player = new AudioPlayerPcpItemManagerHelpers(config, entryId);

            this.player.init();
          })
          .catch((error) => {
            console.error("Failed to load the script:", error.message);
          });
      }
    });
  }
}

export default AudioPlayerPcpListManagerHelpers;
