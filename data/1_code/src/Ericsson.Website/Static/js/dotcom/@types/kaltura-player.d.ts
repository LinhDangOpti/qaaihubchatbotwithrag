

declare namespace KalturaPlayer {
    // Define the structure of the KalturaPlayer namespace here
    // For example:
    interface Player {
      // Define the properties and methods of the Player interface
      // Example:
      currentTime: number;
      duration: number;
      // Add other properties and methods you need
    }
  
    interface Event {
      // Define the properties and methods of the Event interface
      // Example:
      TIME_UPDATE: string;
      PROGRESS: string;
      // Add other event types
    }
  }
  
  export { KalturaPlayer }