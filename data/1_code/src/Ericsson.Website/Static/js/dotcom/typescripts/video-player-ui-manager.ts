import PlayerBase from "./helpers/player-base";

class VideoPlayerUIManager extends PlayerBase {
  init() {
    this.registryCustomPlugin("GTMPlugin");
    this.run();
  }
}

export default VideoPlayerUIManager;
