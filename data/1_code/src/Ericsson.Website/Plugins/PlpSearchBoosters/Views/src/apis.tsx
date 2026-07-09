import axios, { AxiosError } from "axios";
import { toast } from "react-toastify";

export interface FileResponseModel {
    messages?: string[];
    isSuccess?: boolean;
}

export interface PlpResponseModel {
    contentId: string,
    contentLanguage: string,
    contentName: string,
    isBoosted: boolean,
    isOutdated: boolean,
    editUrl: string,
    publicUrl: string,
}

export interface PaginationOuput<T> {
    pageNo: number,
    pageSize: number,
    totalCount: number,
    items: Array<T>,
}


axios.defaults.headers.common['X-Requested-With'] = 'XMLHttpRequest';
const GENERAL_ERROR_MESSAGE = 'Oops! You can see error details in DevTools console.';
const GET_TABLE_DATA_API_URL = '/PlpSearchBooster/get';
const POST_FILE_API_URL = '/PlpSearchBooster/upload';

export const getPlpSearchAsync = async (page = 1, pageSize = 50) => {
    try {
        const res = await axios.get(`${GET_TABLE_DATA_API_URL}?pageNo=${page}&pageSize=${pageSize}`);
        return res.data.data as PaginationOuput<PlpResponseModel> ;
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

export const postFileAsync = async (file: File) => {
    try {
        const formData = new FormData();
        formData.append('file', file);

        const res = await axios.post(POST_FILE_API_URL, formData, {
            headers: {
                'Content-Type': 'multipart/form-data',
            },
        });

        return res.data as FileResponseModel;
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
