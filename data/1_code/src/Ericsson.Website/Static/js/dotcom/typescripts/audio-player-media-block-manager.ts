import MediaBlockPlayerManagerHelpers from "./helpers/audio-player-media-block-manager-helpers";

const mediaBlockPlayer = new MediaBlockPlayerManagerHelpers('.js-audio-player-media-block');

mediaBlockPlayer.init();

export { mediaBlockPlayer };