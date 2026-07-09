import axios, { AxiosError } from "axios";
import { toast } from "react-toastify";

export type GenericResponseModel<T> = {
    message?: string;
    isSuccess: boolean;
    data?: T,
}

export type WebExperimentationMassEditPluginSettings = {
    pageIds: string[],
    shouldEnable: boolean,
    notificationReceiverEmail: string,
}

axios.defaults.headers.common['X-Requested-With'] = 'XMLHttpRequest';
axios.defaults.headers.common["requestverificationtoken"] = (document.querySelector('input[name="__RequestVerificationToken"]') as HTMLInputElement).value;
const GENERAL_ERROR_MESSAGE = 'Oops! You can see error details in DevTools console.';

export const submitSettingsFormAsync = async (selectedPages: string[], shouldEnable: boolean) => {
    try {
        const res = await axios.post('/WebExperimentationMassEditPlugin/SaveSettings', {
            pageIds: selectedPages,
            shouldEnable,
        });

        return res.data as GenericResponseModel<null>;
    }
    catch (err) {
        if (err instanceof AxiosError && err.response?.status === 401) {
            handle401Response(err);
            return;
        }

        toast.error(GENERAL_ERROR_MESSAGE);
        console.error("Having issue contacting the web server. It could be a network error. Please try again later.", err);
    }
};

export const getSettingsAsync = async () => {
    try {
        const res = await axios.get('/WebExperimentationMassEditPlugin/GetSettings');
        return res.data as GenericResponseModel<WebExperimentationMassEditPluginSettings>;
    }
    catch (err) {
        if (err instanceof AxiosError && err.response?.status === 401) {
            handle401Response(err);
            return;
        }

        toast.error(GENERAL_ERROR_MESSAGE);
        console.error("Having issue contacting the web server. It could be a network error. Please try again later.", err);
    }
};

const handle401Response = (err: AxiosError) => {
    toast.error('Your session is over. Please reload the page and sign in again.');
    throw err;
};
