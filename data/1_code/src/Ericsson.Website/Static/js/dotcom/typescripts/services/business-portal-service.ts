import { CommonApiResposeData } from '@dotcom/typescripts/models/api-response';
import {
    CommonApiService,
    errorPrefix,
} from '@dotcom/typescripts/services/common-api-service';

export class BusinessPortalApiService extends CommonApiService {
    protected async _proccessingApiResult<T>(response: Response) {
        if (response.ok) {
            const apiResponseData = (await response.json()) as CommonApiResposeData<T>;
            if (!apiResponseData.Result) {
                throw new Error(`${errorPrefix}: ${apiResponseData.ErrorMessage}`);
            }

            return apiResponseData.Data;
        }
        const errorMessage = await response.text();
        console.error(`${errorPrefix}: ${errorMessage}`);
        throw new Error(`${errorPrefix}: Please try again later`);
    }

}
