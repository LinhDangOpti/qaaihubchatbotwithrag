import * as classNames from "classnames";
import { FormEvent, useState } from "react";
import { toast } from "react-toastify";
import { purgeAsync } from "./apis";
import Spinner from "./Spinner";

const MAX_URL_COUNT = 100;

const GENERAL_ERROR_MESSAGE = 'Oops! You can see error details in DevTools console.';
const PurgeMediaBankForm = () => {
    const [areaText, setAreaText] = useState('')
    const [isTouched, setIsTouched] = useState(false)
    const [isLoading, setIsLoading] = useState(false)
    const urls = areaText.split('\n').filter(x => !!x)
    const isMaxUrlCountExceeded = urls.length > MAX_URL_COUNT;
    const isFormValid = urls.length > 0 && !isMaxUrlCountExceeded && !urls.find(x => !x.startsWith('https://mediabank.ericsson.net/')
        && !x.startsWith('https://origin-mediabank.ericsson.net/')
        && !x.startsWith('https://mediabank-acc.ericsson.net/')
        && !x.startsWith('https://origin-mediabank-acc.ericsson.net/')
        && !x.startsWith('https://ewstest.ericsson.com/')
        && !x.startsWith('https://www.ericsson.com/')
        || x.indexOf('*') >= 0)

    const onInputUrls = (e: FormEvent<HTMLTextAreaElement>) => {
        const target = e.target as HTMLInputElement
        setAreaText(target.value)
        setIsTouched(true);
    }

    const onPurgeButtonClick = async () => {
        if (isFormValid) {
            setIsLoading(true)

            try {
                const { data } = await purgeAsync(urls)
                if (data && data.isSuccess) {
                    toast.success('Succeeded. It may take up to 30 seconds for the purge to take effect. Please wait a little before checking.')
                } else {
                    console.error('Our server has trouble contacting cloudflare service.', data);
                    toast.error('Our server has trouble contacting cloudflare service.', data)
                }
            } finally {
                setIsLoading(false)
            }
        }
    }

    return (
        <>
            <div className='row' style={{ position: isLoading ? 'relative' : 'inherit' }}>
                {isLoading && <Spinner />}
                <div className="col-md-3">
                    <label>Mediabank, Page Urls</label>
                    <div className="secondary-label">Enter each absolute url in a separate line. Urls must start with one of these values: 'https://mediabank.ericsson.net/', 'https://mediabank-acc.ericsson.net/','https://origin-mediabank.ericsson.net/', 'https://origin-mediabank-acc.ericsson.net/', 'https://ewstest.ericsson.com/', 'https://www.ericsson.com/' AND must not contains wildcard (*) character.</div>
                </div>
                <div className="col-md-6">
                    <textarea
                        className={classNames("form-control", {
                            'is-valid': isTouched && isFormValid,
                            'is-invalid': isTouched && !isFormValid,
                        })}
                        rows={5}
                        placeholder="Enter each absolute url in a separate line"
                        onInput={onInputUrls}
                        value={areaText}></textarea>
                    <div className={classNames("secondary-label text-end", { 'invalid-feedback': isMaxUrlCountExceeded })}>{urls.length}/{MAX_URL_COUNT}</div>
                    <div className='invalid-feedback'>Urls must start with one of these values: 'https://mediabank.ericsson.net/', 'https://mediabank-acc.ericsson.net/','https://origin-mediabank.ericsson.net/', 'https://origin-mediabank-acc.ericsson.net/', 'https://ewstest.ericsson.com/', 'https://www.ericsson.com/' AND must not contains wildcard (*) character.</div>
                </div>
                <div className="col-md-3">
                    <button
                        type="button"
                        className="btn btn-primary mb-3"
                        onClick={onPurgeButtonClick}
                        disabled={!isFormValid}>Purge</button>
                </div>
            </div>
        </>
    )
}

export default PurgeMediaBankForm;