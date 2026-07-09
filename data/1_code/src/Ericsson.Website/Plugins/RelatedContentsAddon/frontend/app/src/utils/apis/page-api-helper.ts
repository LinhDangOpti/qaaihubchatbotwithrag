import axios from 'axios';
import { toast } from 'react-toastify';

import {
    BaseApiData,
    PageConfiguration,
    PagingModel,
    RelatedInfoModel,
    ReplaceExternalLinkModel,
    ReplaceExternalLinkTestModel,
    ReplaceInternalLinkTestModel,
    ReplaceLinkModel,
    ReplacementMode,
    UpdateReferencesResults,
} from '../../models/common';

axios.defaults.headers.common['X-Requested-With'] = 'XMLHttpRequest'
const GENERAL_ERROR_MESSAGE = 'Oops! You can see error details in DevTools console.';

export class ReferencesApiHelper {
    static _basePath = '/api/addons/related-contents/';
    static getConfiguration = async () => {
        const responseData = await ReferencesApiHelper.getData<PageConfiguration>(`configuration`);
        return responseData;
    }

    static getInternalReferences = async (contentId: string, pageNumber: number, pageSize: number, rootId: string = undefined) => {
        const responseData = await ReferencesApiHelper.postData<PagingModel<RelatedInfoModel>>('query-internal-related-links', { contentId, rootId, pageNumber, pageSize });
        return responseData;
    }

    static getExternalReferences = async (externalLink: string, pageNumber: number, pageSize: number, replacementMode: ReplacementMode, rootId: string = undefined) => {
        const responseData = await ReferencesApiHelper.postData<PagingModel<RelatedInfoModel>>('query-external-related-links', { url: externalLink, pageNumber, pageSize, replacementMode, rootId });
        return responseData;
    }

    static async replaceInternalLinks(data: ReplaceLinkModel) {
        const replaceResponse = await ReferencesApiHelper.postData<UpdateReferencesResults>('replace-internal-links', data);
        return replaceResponse;
    }

    static async replaceExternalLinksConfig(data: ReplaceExternalLinkModel) {
        const replaceResponse = await ReferencesApiHelper.postData<UpdateReferencesResults>('replace-external-links', data);
        return replaceResponse;
    }

    static async saveInternalLinks(data: ReplaceInternalLinkTestModel) {
        const replaceResponse = await ReferencesApiHelper.postData<UpdateReferencesResults>('save-internal-links-config', data);
        return replaceResponse;
    }

    static async saveExternalLinksConfig(data: ReplaceExternalLinkTestModel) {
        const replaceResponse = await ReferencesApiHelper.postData<UpdateReferencesResults>('save-external-links-config', data);
        return replaceResponse;
    }


    static async validateExternalLinks(data: ReplaceExternalLinkTestModel) {
        data.isTest = true;
        const results = await ReferencesApiHelper.postData<UpdateReferencesResults>('validate-external-links-config', data);
        return results;
    }

    static async validateInternalLinks(data: ReplaceInternalLinkTestModel) {
        data.isTest = true;
        const results = await ReferencesApiHelper.postData<UpdateReferencesResults>('validate-internal-links-config', data);
        return results;
    }

    static async postData<T = any>(path: string, data: any) {
        try {

            const response = await fetch(`${ReferencesApiHelper._basePath}${path}${window.location.search}`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(data),
            });
            const results = await response.json() as BaseApiData<T>;
            if (!results.isSuccess) {
                throw new Error(results.errorMessage || GENERAL_ERROR_MESSAGE);
            }
            return results.data;
        } catch (error) {
            console.error('Error posting data:', error);
            toast.error("Having issue contacting the web server. Please try again later." + error);
        }
    }

    static async getData<T = any>(path: string) {
        try {
            const response = await fetch(`${ReferencesApiHelper._basePath}${path}${window.location.search}`);
            const results = await response.json() as BaseApiData<T>;
            if (!results.isSuccess) {
                throw new Error(results.errorMessage || GENERAL_ERROR_MESSAGE);
            }
            return results.data;
        }
        catch (err) {
            console.error("Having issue contacting the web server. It could be a network error. Please try again later.", err);
            toast.error("Having issue contacting the web server. Please try again later. " + err);
        }
    }
}
