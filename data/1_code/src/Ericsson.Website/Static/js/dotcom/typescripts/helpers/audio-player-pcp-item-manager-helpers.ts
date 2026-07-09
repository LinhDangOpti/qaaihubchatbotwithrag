import PlayerBase from "./player-base";

class AudioPlayerPcpItemManagerHelpers extends PlayerBase {
    init() {
        this.registryCustomPlugin("GTMPlugin");
        this.run();
    }
}

export default AudioPlayerPcpItemManagerHelpers;