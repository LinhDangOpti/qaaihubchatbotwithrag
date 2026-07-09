
/**
 * Encodes a string by creating a new HTML div element, setting its innerText to the input value,
 * and returning the innerHTML of the div. This is a simple way to encode special characters in a string
 * to their corresponding HTML entities.
 *
 * @param {string} value - The string to encode.
 * @return {string} The encoded string.
 */
const htmlEncode = (value: string) => {
  const div = document.createElement('div');
  div.innerText = value;

  return div.innerHTML;
}

export { htmlEncode }
