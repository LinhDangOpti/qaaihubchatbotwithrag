import AudioPlayerPcpListManagerHelpers from "./helpers/audio-player-pcp-list-manager-helpers";

const pcpPlayer = new AudioPlayerPcpListManagerHelpers('.js-audio-player-pcp');

pcpPlayer.init();

export { pcpPlayer };