import CommonUtils from "./common-utils"; // Import the debounce function from your module
import DataLayerService from "./helpers/dataLayerService";

const TrackingBlockInViewport = {
    trackingDataLayerBlocks: (block: HTMLElement) => {
        const blockId = block.dataset.contentId;
        const blockName = block.dataset.contentName;
        const isTracked = block.dataset.contentTracking;
    
        if (blockId && blockName && isTracked === 'false') {
            DataLayerService.sendBlockEvent({
                'blockId': blockId,
                'blockName': blockName
            });
        }
    
        block.dataset.contentTracking = "true";
    },
    isElementInViewport: (block: HTMLElement) => {
        const elementRect = block.getBoundingClientRect();
        const windowHeight = window.innerHeight;
    
        // Check if the element's top is within the viewport
        const topVisible = elementRect.top >= 0 && elementRect.top <= windowHeight;
    
        // Check if the element's bottom is within the viewport
        const bottomVisible = elementRect.bottom >= 0 && elementRect.bottom <= windowHeight;
    
        // Check if the element is taller than the viewport and partially visible
        const partiallyVisible = elementRect.top < 0 && elementRect.bottom > windowHeight;
    
        return topVisible || bottomVisible || partiallyVisible;
    },
    initTrackingBlock: () => {
        const blocks = Array.from(document.querySelectorAll("div.block")) as HTMLElement[];
        blocks.forEach(blockItem => {
            if (TrackingBlockInViewport.isElementInViewport(blockItem)) {
                TrackingBlockInViewport.trackingDataLayerBlocks(blockItem);
            }
        });
    }
}

window.addEventListener('scroll', CommonUtils.debounce(TrackingBlockInViewport.initTrackingBlock, 1000));
TrackingBlockInViewport.initTrackingBlock();
