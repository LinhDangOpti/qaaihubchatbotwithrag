/* eslint-disable @typescript-eslint/no-explicit-any */
export { };
declare global {
    interface Window {
        bootstrap: any,
        isReady: boolean,
        currentContext: {
            parentLink: string,
            language: string,
            publicUrl: string,
            editablePreviewUrl: string,
            dataType: string,
            hasTemplate: true,
            uri: string,
            previewUrl: string,
            name: string,
            version: number,
            type: string,
            id: string,
            contentGuid: string,
            key: string,
        },
        epiLibs: {
            topic: {
                subscribe: (topic: string, handler: (...args: any) => any) => any,
                publish: (topic: string, data: any, sender: any) => any
            },
            _ContextMixin: any,
            CMSModule: any,

        }

    }
}