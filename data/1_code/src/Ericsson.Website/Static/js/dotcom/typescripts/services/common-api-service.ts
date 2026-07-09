
export const errorPrefix = "Error while proccessing request";
export class CommonApiService {

    public async postData<T = any>(url, data: any, header: Record<string, string> = {}) {
        const response = await fetch(url, {
            body: JSON.stringify(data),
            method: 'POST',
            headers: {
                "Content-Type": "application/json; charset=utf-8",
                ...(header || {})
            },
        })

        return await this._proccessingApiResult<T>(response);

    }

    public async getData<T = any>(url, header: Record<string, string> = {}) {
        const response = await fetch(url, {
            headers: {
                ...(header || {})
            },
        })

        return await this._proccessingApiResult<T>(response);

    }

    protected async _proccessingApiResult<T>(response: Response) {
        if (response.ok) {
            const apiResponseData = (await response.json()) as T
            // if (!apiResponseData.Result) {
            //     throw new Error(`${errorPrefix}: ${apiResponseData.ErrorMessage}`)
            // }

            return apiResponseData;
        }
        const errorMessage = await response.text();
        console.error(`${errorPrefix}: ${errorMessage}`);
        throw new Error(`${errorPrefix}: Please try again later`);
    }
}

