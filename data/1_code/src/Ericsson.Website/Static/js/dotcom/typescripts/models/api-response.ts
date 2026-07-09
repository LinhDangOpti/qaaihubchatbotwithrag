export type ApiDataResponse<T> = {
    errorMessage?: string;
    developmentMessage?: string;
    errorDetails?: ErrorDetail[]; // Assuming ErrorDetail is another type
    data: T;
    isSuccess: boolean;
};

export type ErrorDetail = {
    code: string;
    message: string;
    id: string;
};


export type CommonApiResposeData<T = any> = {
    ErrorMessage: string;
    Result: boolean;
    Data: T
}