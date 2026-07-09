export interface JobSettingsResponse<T> {
    errorMessage: string | null;
    errorDetails: ErrorDetail[] | null;
    data: T | null;
    isSuccess: boolean;
}

export interface ErrorDetail {
    id: string;
    message: string;
}