var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
import axios, { AxiosError } from "axios";
import { toast } from "react-toastify";
axios.defaults.headers.common['X-Requested-With'] = 'XMLHttpRequest';
const GENERAL_ERROR_MESSAGE = 'Oops! You can see error details in DevTools console.';
const GET_TABLE_DATA_API_URL = '/PlpSearchBooster/get';
const POST_FILE_API_URL = '/PlpSearchBooster/upload';
export const getPlpSearchAsync = (page = 1, pageSize = 50) => __awaiter(void 0, void 0, void 0, function* () {
    var _a;
    try {
        const res = yield axios.get(`${GET_TABLE_DATA_API_URL}?pageNo=${page}&pageSize=${pageSize}`);
        return res.data.data;
    }
    catch (err) {
        if (err instanceof AxiosError && ((_a = err.response) === null || _a === void 0 ? void 0 : _a.status) === 401) {
            handle401Response(err);
            return;
        }
        toast.error(GENERAL_ERROR_MESSAGE);
        console.error("Having issue contacting the web server. It could be a network error. Please try again later.", err);
    }
});
export const postFileAsync = (file) => __awaiter(void 0, void 0, void 0, function* () {
    var _b;
    try {
        const formData = new FormData();
        formData.append('file', file);
        const res = yield axios.post(POST_FILE_API_URL, formData, {
            headers: {
                'Content-Type': 'multipart/form-data',
            },
        });
        return res.data;
    }
    catch (err) {
        if (err instanceof AxiosError && ((_b = err.response) === null || _b === void 0 ? void 0 : _b.status) === 401) {
            handle401Response(err);
            return;
        }
        toast.error(GENERAL_ERROR_MESSAGE);
        console.error("Having issue contacting the web server. It could be a network error. Please try again later.", err);
    }
});
const handle401Response = (err) => {
    toast.error('Your session is over. Please reload the page and sign in again.');
    throw err;
};
