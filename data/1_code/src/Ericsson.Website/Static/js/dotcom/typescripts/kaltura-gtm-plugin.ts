import DataLayerService from "./helpers/dataLayerService";

const eventTypesMap: Record<string, string> = {
  coreEvents: "Core",
  UIEvents: "UI",
  playlistEvents: "Playlist",
  castEvents: "Cast",
};

function KalturaPlayerGTMPlugin() {
  if (typeof window.KalturaPlayer === "undefined") {
    console.warn("KalturaPlayer is not defined");
    return;
  }
  

  return class GTMPlugin extends window.KalturaPlayer.BasePlugin {
    constructor(name: string, player: any, config: Record<string, any>) {
      super(name, player, config);
      this.aggregatePlayerEvents(player);
      this.initEventsListeners();
      this.requireEvent(player, this.eventManager);
    }

    static defaultConfig = {
      customEventsTracking: {
        custom: [],
        preset: {
          coreEvents: false,
          UIEvents: false,
          playlistEvents: false,
          castEvents: false,
        },
        type: "video",
      },
    };

    static isValid(player: any): boolean {
      return true;
    }

    destroy() {}

    reset() {}

    initEventsListeners() {
      const trackedEvents = new Set(this.config.customEventsTracking.custom);

      for (const [presetOption, isTrackEnabled] of Object.entries(
        this.config.customEventsTracking.preset
      )) {
        if (isTrackEnabled) {
          const eventType = eventTypesMap[presetOption];
          Object.values(this.player.Event[eventType]).forEach((customEvent) => {
            if (this.isNotHighFrequencyEvent(customEvent)) {
              trackedEvents.add(customEvent);
            }
          });
        }
      }

      trackedEvents.forEach((customEvent) => {
        this.trackEvent(this.player, customEvent, this.eventManager);
      });      
    };

    isNotHighFrequencyEvent(customEvent: any): boolean {
      const playerEvents = window.KalturaPlayer.Event.Core;
      return ![
        playerEvents.TIME_UPDATE,
        playerEvents.PROGRESS,
        playerEvents.FPS_DROP,
        playerEvents.FRAG_LOADED,
        playerEvents.AD_PROGRESS,
        playerEvents.TEXT_CUE_CHANGED,
      ].includes(customEvent);
    }

    aggregatePlayerEvents(player: any): Set<string> {
      const allPlayerEvents = {
        ...player.Event.Core,
        ...player.Event.UI,
        ...player.Event.Playlist,
        ...player.Event.Cast,
      };
      return new Set(Object.values(allPlayerEvents));
    }

    trackEvent(player: any, customEvent: any, eventManager: any) {
      customEvent = customEvent.trim();
  
      const allPlayerEvents = this.aggregatePlayerEvents(player);
  
      if (!allPlayerEvents.has(customEvent)) {
        this.logger.warn(`'${customEvent}' is an invalid player event`);
        return;
      }
  
      eventManager.listen(player, customEvent, (event: any) => {
        const eventPayload = this.getEventPayload(player, event);
        const dataLayerVariablePayload = {
          [`${event.type}-payload`]: eventPayload,
        };
        DataLayerService.push(event.type, {
            ...dataLayerVariablePayload,
          });
      });
    }

    getEventPayload(player: any, event: any): Record<string, any> {
      const eventPayload = event.payload !== undefined ? event.payload : {};
      
      // add video length to data layer
      if (typeof player.sources.duration === "number") {
        // convert to string as it is easier for Analytics team to work with
        eventPayload["entry_length"] = player.sources.duration.toString();
      }
  
      if (typeof player.sources.metadata.name === "string") {
        eventPayload["entry_name"] =
          (player.plugins.GTMPlugin.config.type === "audio" ? "POD: " : "") +
          player.sources.metadata.name.trim();
      }
  
      if (typeof player.sources.metadata.entryId === "string") {
        eventPayload["entry_id"] = player.sources.metadata.entryId;
      }
  
      return eventPayload;
    }

    trackPlaybackTime(player: any) {
      const rates = [0, 0.25, 0.5, 0.75, 1];
      const rateFired = new Set<number>();
  
      return (event: any) => {
        rates.forEach((rate) => {
          const currentTimeRatio = player.currentTime / player.duration;
          const eventPayload = this.getEventPayload(player, event);
  
          if (rateFired.has(rate)) return;
  
          if (currentTimeRatio >= rate) {
            rateFired.add(rate);
            const event_category =
              rate === 0 ? "start" : `progress ${rate * 100}%`;
  
              DataLayerService.sendKalturaPlayerEvent({
                event_category,
                [`kaltura-player-payload`]: eventPayload,
              });
          }
        });
      };
    }

    requireEvent (player: any, eventManager: any) {
      eventManager.listen(
        player,
        player.Event.Core.TIME_UPDATE,
        this.trackPlaybackTime(player)
      );
    }
  };
}

export default KalturaPlayerGTMPlugin;
