import DataLayerService from "./dataLayerService";

/**
 * Add event to calendar button to push dataLayer
 */
class AddEventToCalendarHelpers {
  init() {
    // add event to body to catch all action even element has been loaded by ajax
    document.body.addEventListener('click', this.handleClick.bind(this));
  }

  handleClick(event: MouseEvent) {
    // if site don't have dataLayer, we don't need to push it, of course
    if(!window.dataLayer) {
      return;
    }

    const target = event.target as HTMLElement;

    // we only push dataLayer when clicking to the calendar button
    if(!event.target || !target.closest('.js-add-event-to-calendar')) {
      return;
    }

    // disable default behavior on this button because this behavior has been override by this function
    event.preventDefault();
    const title = target.dataset.title;
    const eventType = target.dataset.eventType;

    // push data to dataLayer
    DataLayerService.sendCalendarAdd({
      'calendarItem': title,
      'calendarEventtype': eventType
    });

    // make a queue on setTimeout to make sure data has been push to dataLayer before redirect or something like that
    setTimeout(() => {
      const anchor = document.createElement('a');

      anchor.href = (target as HTMLAnchorElement).href;
      anchor.dispatchEvent(new MouseEvent('click', event));
    }, 110);
  }
};

export default AddEventToCalendarHelpers;