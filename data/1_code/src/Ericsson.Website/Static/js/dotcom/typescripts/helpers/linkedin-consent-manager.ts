import DataLayerService from "./dataLayerService";
import { getCookiePurposeNames } from "./get-cookie-purpose-names";

const NAME = 'set';
const USER_DATA = 'user_data';

class LinkedinConsentManager {
    purposeNames?: string[];

    init() {
        this.pushLinkedinConsent();

        window.__cmp && window.__cmp("addEventListener", ["consent", () => {
            this.pushLinkedinConsent();
        }, false], null);
    }

    pushLinkedinConsent() {
        this.purposeNames = getCookiePurposeNames();

        if(this.purposeNames.includes("marketing")) {
            this.pushDataLayer();
        }
    }


    pushDataLayer() {
        const id = (new URL(window.location.href))?.searchParams?.get('li_fat_id');
        
        id && DataLayerService.sendLinkedinVisitor(NAME, USER_DATA, { linkedinFirstPartyId: id });
    }
}

export default LinkedinConsentManager;