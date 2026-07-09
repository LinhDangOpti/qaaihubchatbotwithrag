declare module '*.hbs' {
  const template: (context: any) => string;
  export default template;
}

declare module 'handlebars.runtime' {
  namespace HandlebarsRuntime {
    export function registerHelper(name: string, fn: Handlebars.HelperDelegate): any;
    export function SafeString(value: string): void;
  }

  export = HandlebarsRuntime;
}
  