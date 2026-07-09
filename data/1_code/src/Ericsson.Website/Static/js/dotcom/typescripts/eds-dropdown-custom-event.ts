/**
 * Creates a custom event with the specified event name and parameters.
 * @param event The name of the custom event.
 * @param params An object containing the parameters for the custom event.
 * @returns The created custom event.
 */
const CustomEvent = (event: string, params: { bubbles: boolean, cancelable: boolean, detail: string }) => {
  const evt = document.createEvent('CustomEvent');

  params = params || { bubbles: false, cancelable: false, detail: undefined };
  evt.initCustomEvent(event, params.bubbles, params.cancelable, params.detail);

  return evt;
};

if (
  typeof window.CustomEvent !== "function" || window.CustomEvent.toString().indexOf('CustomEventConstructor') < 0
) {
  CustomEvent.prototype = window.Event.prototype;
  window.CustomEvent = CustomEvent as any;
}

export { CustomEvent };