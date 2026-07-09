import * as classNames from "classnames";
import { FormEvent, useState } from "react";
import { toast } from "react-toastify";
import { purgeAsync } from "../apis";
import Spinner from "../Spinner";
import { delay } from "../extentions";

const CacheByKeys = () => {
    const [areaText, setAreaText] = useState('')
    const [isLoading, setIsLoading] = useState(false);
    const [formIsValid, setFormIsValid] = useState(false);
    const keys = areaText.split('\n').filter(x => !!x).map(m => m.trim())

    const onInputChange = (e: FormEvent<HTMLTextAreaElement>) => {
        const target = e.target as HTMLInputElement
        setAreaText(target.value);
        setFormIsValid(!!target.value);
    }

    const onPurgeButtonClick = async () => {
        setIsLoading(true)
        await delay();
        try {
            const postUrl = "clear-cache-keys";
            const { data } = await purgeAsync(postUrl, keys);
            if (data && data.isSuccess) {
                toast.success(`Succeeded. Server cache is clear for keys ${areaText}`)
            } else {
                toast.error('Clear cache keys got error', data)
            }
        } finally {
            setIsLoading(false)
        }
    }

    return (
        <>
            <div className='row' style={{ position: isLoading ? 'relative' : 'inherit' }}>
                {isLoading && <Spinner />}
                <div className="col-md-3">
                    <label>Clear sever cache by content link</label>
                    <div className="secondary-label">Clear server cache by content link, force server get latest data from CMS</div>
                </div>
                <div className="col-md-6">
                    <textarea
                        className={classNames("form-control")}
                        rows={5}
                        placeholder="Enter cache keys in separate line"
                        onChange={onInputChange}
                        value={areaText}></textarea>
                </div>
                <div className="col-md-3">
                    <button
                        type="button"
                        className="btn btn-primary mb-3"
                        disabled={!formIsValid}
                        onClick={onPurgeButtonClick}
                    >Clear cache</button>
                </div>
            </div>
        </>
    )
}

export default CacheByKeys;