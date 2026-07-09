import {FormEvent, useState} from "react";
import {CacheMode} from "../models";
import CacheByKeys from "./cache-keys-page";
import CacheByRefs from "./cache-references-page";

type CacheControl = {
    apiPath: string;
    heading: string;
    description: string;
    cacheMode: CacheMode;

}
const cacheControlData: CacheControl[] = [
    {
        apiPath: "clear-cache-keys",
        description: "Clear server cache by keys, force server get latest data from CMS",
        heading: "",
        cacheMode: CacheMode.CacheKeyMode
    },
    {
        apiPath: "clear-cache-keys",
        description: "Clear server cache by content links, force server get latest data from CMS",
        heading: "Clear sever cache by content links",
        cacheMode: CacheMode.ContentIdMode
    }
];
const CacheControlPage = () => {
    const [cacheMode, setCacheMode] = useState(CacheMode.ContentIdMode);

    const onChangeMode = async (e: FormEvent<HTMLSelectElement>) => {
        const target = e.target as HTMLSelectElement;
        setCacheMode(parseInt(target.value));
    }

    const renderModeView = () => {
        switch (cacheMode) {
            case CacheMode.CacheKeyMode:
                return <CacheByKeys></CacheByKeys>
            default:
                return <CacheByRefs></CacheByRefs>
        }
    }
    return (
        <>
            <div className='' style={{position: 'inherit'}}>
                <div className="select-mode row" style={{marginBottom: "20px"}}>
                    <div className="col-md-3"><label> Select Cache Mode</label></div>
                    <div className="col-md-6">
                        <select value={cacheMode} onChange={onChangeMode} className="form-control">
                            <option value={CacheMode.CacheKeyMode}>Cache By Keys</option>
                            <option value={CacheMode.ContentIdMode}>Cache By Ids</option>
                        </select>
                    </div>
                </div>
                <div>
                    {renderModeView()}
                </div>
            </div>
        </>
    )
}

export default CacheControlPage;