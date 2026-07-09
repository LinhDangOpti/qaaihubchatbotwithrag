import { ApiDataResponse } from './models/api-response';

type AntiForgeryToken = {
    requestToken: string;
    formFieldName: string;
    headerName: string;
    cookieToken: string;
};
class FormHelper {
    private _apiBasePath: string = "/api/form";
    private _tokenPath: string = "/generate-forgery-token";
    /**
     *
     */
    constructor() {

    }
    async replaceFormsToken() {
        const episerverFormElements = document.querySelectorAll('form.EPiServerForms');
        if (!episerverFormElements.length) {
            return;
        }
        const token = await this.getToken();
        if (!token) {
            return;
        }
        episerverFormElements.forEach(form => {
            this.replaceFormToken(form, token)
        });
    }
    private replaceFormToken(form: Element, token: AntiForgeryToken) {
        const input = form.querySelector(`input[name=${token.formFieldName}]`) as HTMLInputElement;
        if (!input) {
            return;
        }
        input.value = token.requestToken;
    }


    private async getToken(): Promise<AntiForgeryToken | undefined> {
        try {
            const tokenApiResponse = await fetch(`${this._apiBasePath}${this._tokenPath}`);
            if (!tokenApiResponse.ok) {
                throw new Error("Fail to get token")
            }

            const responseData = await tokenApiResponse.json() as ApiDataResponse<AntiForgeryToken>;
            if (!responseData.isSuccess) {
                throw new Error(responseData.errorMessage);
            }
            return responseData.data;
        } catch (error) {
            console.error("get token error", error)
            return undefined;
        }
    }

}

new FormHelper().replaceFormsToken();

export default FormHelper;
