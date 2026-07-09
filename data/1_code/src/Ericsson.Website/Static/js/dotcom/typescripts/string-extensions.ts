interface String {
  format(...args: any[]): string;
  eriDecodeBase64(): string;
}

String.prototype.eriDecodeBase64 = function (): string {
  const decoded = atob(this.toString());
  const bytes = new Uint8Array(decoded.split('').map((x, i) => x.charCodeAt(0)));
  const decoder = new TextDecoder(); // default is utf-8
  return decoder.decode(bytes);
};

// Implement the custom method
String.prototype.format = function (...args: any[]): string {
  return this.replace(/{(\d+)}/g, (match: any, number: any) => {
    return typeof args[number] !== 'undefined'
      ? args[number]
      : match;
  });
};


