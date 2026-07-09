import DataLayerService from "./helpers/dataLayerService";

class KalturaEventDataManager {
    eventListeners: { [key: string]: (data: any) => void; };
    kalturaEvents: string[];
    player: any;
    eventShowContainer?: HTMLElement;
    targetId: string;

    /**
     * Constructs the KalturaEventDataManager with the given configuration.
     * @param config The configuration object for the KalturaEventDataManager.
     */
    constructor(config) {
        this.eventListeners = {};
        this.kalturaEvents = [];
        this.player = config.player;
        this.eventShowContainer = config.eventShowContainer;

        if(config.player) {
            this.kalturaEvents.push(...[
                config.player.Event.FIRST_PLAY,
                config.player.Event.PAUSE,
                config.player.Event.MEDIA_LOADED,
                config.player.Event.PLAY,
                config.player.Event.VOLUME_CHANGE,
                config.player.Event.ENTER_FULLSCREEN,
                config.player.Event.EXIT_FULLSCREEN,
                config.player.Event.UI.USER_CLICKED_UNMUTE,
                config.player.Event.UI.USER_CLICKED_MUTE,
                config.player.Event.ERROR,
                config.player.Event.SEEKED,
            ]);
        }

        this.targetId = config.targetId || '';

        this.setupEventHandler();
    }

    /**
     * Handles the event job logic for a given Kaltura event.
     * @param eventName The name of the event.
     * @param eventData The data associated with the event.
     */
    cmEventJob(eventName, eventData) {
        let lclEventData = {};

        lclEventData = this.targetId ? {video_id: this.targetId} : {status: true};

        DataLayerService.push('kaltura_video_event.' + eventName, { 'kaltura': lclEventData });

        if (window.location.hash.indexOf('kaltura-debug') !== -1 && this.eventShowContainer) {
            this.eventShowContainer.style.display = 'block';
            this.eventShowContainer.innerHTML = this.eventShowContainer.innerHTML + '<div style="border-bottom:1px dotted rgba(255,255,255,0.3); padding:2px;"><b>' + eventName + '</b> ' + JSON.stringify(lclEventData) + '</div>';
            this.eventShowContainer.scrollTop = this.eventShowContainer.scrollHeight;
        }
    }

    /**
     * Sets up the event handlers for the Kaltura player events.
     */
    setupEventHandler() {
        this.eventListeners[this.player.Event.FIRST_PLAY] = (data) => { this.cmEventJob("firstPlay", data); };
        this.eventListeners[this.player.Event.PAUSE] = (data) => { this.cmEventJob("playerPaused", data); };
        this.eventListeners[this.player.Event.MEDIA_LOADED] = (data) => { this.cmEventJob("mediaLoaded", data); };
        this.eventListeners[this.player.Event.PLAY] = (data) => { this.cmEventJob("playerPlayed", data); };
        this.eventListeners[this.player.Event.VOLUME_CHANGE] = (data) => { this.cmEventJob("volumeChanged", data); };
        this.eventListeners[this.player.Event.ENTER_FULLSCREEN] = (data) => { this.cmEventJob("openFullScreen", data); };
        this.eventListeners[this.player.Event.EXIT_FULLSCREEN] = (data) => { this.cmEventJob("closeFullScreen", data); };
        this.eventListeners[this.player.Event.UI.USER_CLICKED_UNMUTE] = (data) => { this.cmEventJob("unmute", data); };
        this.eventListeners[this.player.Event.UI.USER_CLICKED_MUTE] = (data) => { this.cmEventJob("mute", data); };
        this.eventListeners[this.player.Event.ERROR] = (data) => { this.cmEventJob("mediaError", data); };
        this.eventListeners[this.player.Event.SEEKED] = (data) => { this.cmEventJob("seeked", data); };
    }

    /**
     * Adds all event listeners to the Kaltura player based on the configured events.
     */
    addAllEventListener() {
        if (this.player) {
            this.kalturaEvents.forEach((eventType) => {
                if (this.eventListeners[eventType]) {
                    this.player.addEventListener(eventType, this.eventListeners[eventType]);
                }
            });
        }
    }
}

export default KalturaEventDataManager;