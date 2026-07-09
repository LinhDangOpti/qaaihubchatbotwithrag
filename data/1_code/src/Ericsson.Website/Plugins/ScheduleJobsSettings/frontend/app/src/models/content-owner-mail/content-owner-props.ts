export type ContentOwnerSettingsProps<T> = {
    config: T;
    hasError?: boolean;
    onConfigChange: (config: T) => any;
}