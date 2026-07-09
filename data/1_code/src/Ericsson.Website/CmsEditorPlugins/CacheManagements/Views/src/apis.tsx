import axios, { AxiosError } from "axios"
import { toast } from "react-toastify"

axios.defaults.headers.common['X-Requested-With'] = 'XMLHttpRequest'
const GENERAL_ERROR_MESSAGE = 'Oops! You can see error details in DevTools console.';

export const purgeAsync = async (absoluteUrls: string[]) => {
    try {
        return await axios.post('/editor-plugins/cache-management/PurgeMediaBankUrls', {
            absoluteUrls,
        })
    }
    catch (err) {
        if (err instanceof AxiosError && err.response?.status === 401) {
            handle401Response(err)
            return
        }

        toast.error(GENERAL_ERROR_MESSAGE)
        console.error("Having issue contacting the web server. It could be a network error. Please try again later.", err);
    }
}

const handle401Response = (err: AxiosError) => {
    toast.error('Your session is over. Please reload the page and sign in again.')
    throw err
}
