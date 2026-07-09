import PlayerBase from "./player-base";

class MediaBlockItemPlayerManagerHelpers extends PlayerBase {
    init() {
        this.registryCustomPlugin("GTMPlugin");
        this.run();
    }
}

export default MediaBlockItemPlayerManagerHelpers;