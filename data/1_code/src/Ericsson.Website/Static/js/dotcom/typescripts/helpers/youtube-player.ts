import { YoutubePlayerInstance, YoutubePlayerState } from "@dotcom/@types/youtube-player";
import { waitForYouTubeIframeAPIReady } from "../globalization-util";

class YoutubePlayer {
  element: HTMLElement | null;
  player?: YoutubePlayerInstance;

  constructor(wrapperElement: HTMLElement) {
    this.element = wrapperElement.querySelector<HTMLElement>('.videoplayer-youtubeiframe');
  }

  init() {
    this.insertScript();
    this.createPlayer();
  }

  insertScript() {
    if(globalThis.window?.YT?.Player) {
      return;
    }

    this.addYouTubeIframeAPIReadyEvent();
    
    const script = document.createElement('script');
    script.src = 'https://www.youtube.com/iframe_api';
    script.async = true;
    document.body.appendChild(script);
  }

  addYouTubeIframeAPIReadyEvent() {
    const oldFunction = globalThis.window.onYouTubeIframeAPIReady;

    globalThis.window.onYouTubeIframeAPIReady = () => {
      oldFunction?.();
      this.handleYouTubeIframeAPIReady();
    };
  }

  handleYouTubeIframeAPIReady() {
    globalThis.window.youTubeIframeAPIReady = true;
  }

  async createPlayer() {
    try {
      await waitForYouTubeIframeAPIReady();

      if(!globalThis.window.YT?.Player || !this.element) {
        return;
      }
  
      this.player = new globalThis.window.YT.Player(this.element, {
        events: {
          onStateChange: this.handleStateChange.bind(this),
        },
      });
    } catch (error) {
      console.error('Failed to create YouTube player:', error);
    }
  }

  handleStateChange({ data: playerStatus }: { data: YoutubePlayerState }) {
    const rowMwoi = this.element?.closest('.row-mwoi');

    if(playerStatus === YoutubePlayerState.PLAYING || playerStatus === YoutubePlayerState.BUFFERING) {
      rowMwoi?.classList.add('is-playing-video');
    } else {
      rowMwoi?.classList.remove('is-playing-video');
    }
  }
}

export default YoutubePlayer;