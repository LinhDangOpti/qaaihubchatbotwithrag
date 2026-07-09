export interface YoutubePlayerInstance {
}

export enum YoutubePlayerState {
  UNSTARTED = -1,
  ENDED = 0,
  PLAYING = 1,
  PAUSED = 2,
  BUFFERING = 3,
  CUED = 5,
}

export interface YoutubePlayerOptions {
  events?: {
    onStateChange?: ({ data }: { data: YoutubePlayerState }) => void;
  }
}