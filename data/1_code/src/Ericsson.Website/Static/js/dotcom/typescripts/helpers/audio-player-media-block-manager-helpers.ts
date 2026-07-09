import { loadKalturaPlayerJs } from "./load-script";
import { getHashVersion } from "./video-helpers";
import MediaBlockItemPlayerManagerHelpers from "./audio-player-media-block-item-manager-helpers";
import { PlayerConfigModel } from "./player-base";

class MediaBlockPlayerManagerHelpers {
  pcpPlayerElement: NodeListOf<HTMLElement>;
  player?: MediaBlockItemPlayerManagerHelpers;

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
                }/static/styles/audio-player-media-block.css?${getHashVersion()}`,
              },
            };

            this.player = new MediaBlockItemPlayerManagerHelpers(config, entryId);

            this.player.init();
          })
          .catch((error) => {
            console.error("Failed to load the script:", error.message);
          });
      }
    });
  }
}

export default MediaBlockPlayerManagerHelpers;
