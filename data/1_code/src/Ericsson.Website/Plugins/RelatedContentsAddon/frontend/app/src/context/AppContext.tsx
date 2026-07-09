/* eslint-disable @typescript-eslint/no-explicit-any */
import {
    createContext,
    ReactNode,
    useContext,
    useRef,
    useState,
} from 'react';

import { toast } from 'react-toastify';

import { Button } from '@mui/material';

import Spinner from '../Spinner';
import { delayTime } from '../utils/common-helper';

interface AppContextType {
    isLoading: boolean;
    setIsLoading: React.Dispatch<React.SetStateAction<boolean>>;
    previewIframeRef: React.MutableRefObject<HTMLIFrameElement>;
    showPreviewDialog: (contentLink?: string) => void;
}

const AppContext = createContext<AppContextType | undefined>(undefined);
export const AppProvider: React.FC<{ children: ReactNode }> = ({ children }) => {
    const [isLoading, setIsLoading] = useState(false);
    const previewIframeRef = useRef<HTMLIFrameElement>();
    const previewContainerRef = useRef<HTMLDivElement>();

    const showPreviewDialog = async (contentLink?: string) => {
        try {
            setIsLoading(true)
            await preparePreviewIframe();

            if (previewIframeRef.current?.contentWindow?.isReady) {
                previewIframeRef.current.contentWindow.epiLibs.topic.publish("/epi/shell/context/request",
                    {
                        uri: `epi.cms.contentdata:///${contentLink}`,
                    },
                    {
                        sender: this,
                    })
                new window.bootstrap.Modal('#preview-modal').show();
            }
        } catch (error) {
            previewIframeRef.current = null;
            const previewContainerBody = getPreviewContainerBody()
            if (previewContainerBody) {
                previewContainerBody.innerHTML = ''
            }
            toast.error(`Can't open preview dialog - ${error}`)
            console.error(error);
        }
        finally {
            setIsLoading(false)
        }
    }

    const setupEpiLibs = (previewIframe: HTMLIFrameElement, maxWaitMilliseconds = 5000) => {
        const previewWindow = previewIframe.contentWindow;
        return new Promise((resolve, reject) => {
            if (previewWindow?.epiLibs?.topic) {
                resolve(previewIframe);
                return;
            }

            let totalWaitMilliseconds = 0;
            const waitInterval = 500;
            const intervalCheckId = setInterval(async () => {
                totalWaitMilliseconds += waitInterval;
                if (!previewWindow?.epiLibs?.topic) {
                    if (totalWaitMilliseconds >= maxWaitMilliseconds) {
                        reject("Can't initialize editing page")
                    }
                    return;
                }

                clearInterval(intervalCheckId);
                const contextMixin = previewIframe.contentWindow.epiLibs._ContextMixin();
                console.log('context mixin', contextMixin)

                await contextMixin.getCurrentContext();
                previewWindow.isReady = true;

                const openNewTabEl = previewContainerRef.current.querySelector('.open-new-tab')
                openNewTabEl?.addEventListener('click', () => {
                    console.log('open new tab')
                    window.open(previewWindow.location.href, '_blank')
                });
                const CMSModule = previewWindow.epiLibs.CMSModule;
                if (CMSModule) {
                    console.warn('----------------------disabled cross site redirecting allow preview dialog can access all contents in cms without redirecting to mini sites----------------------')
                    CMSModule.prototype._redirect = function () {
                        return;
                    }
                    resolve(previewIframe);
                }
            }, 500);
        })
    }
    const editPageUrlPath = '/EPiServer/CMS'.toLowerCase();
    const defaultCmsUrl = '/EPiServer/CMS/#context=epi.cms.contentdata:///5&viewsetting=viewlanguage:///en';
    const isInEditPage = (previewIframe: HTMLIFrameElement) => {
        const previewUrlPathLowerCase = previewIframe.contentWindow.location.pathname.toLowerCase();
        return previewUrlPathLowerCase == editPageUrlPath || previewUrlPathLowerCase == `${editPageUrlPath}/`;
    }

    const onIframeLoaded = async (previewIframe: HTMLIFrameElement) => {

        console.warn('--------------------loading iframe--------------')
        await delayTime(500);
        const cmsEditPageClass = 'cms-edit-page';
        if (!isInEditPage(previewIframe)) {
            previewContainerRef.current.classList.remove(cmsEditPageClass);
            console.warn('---------not in cms edit mode---------');
            return;
        }
        previewContainerRef.current.classList.add(cmsEditPageClass);
        await setupEpiLibs(previewIframe);
    }

    const preparePreviewIframe = async () => {
        return new Promise(resolve => {
            if (!previewIframeRef.current) {
                const previewIframe = document.createElement('iframe');
                previewIframeRef.current = previewIframe;
                previewIframe.src = defaultCmsUrl;
                previewIframe.onload = async () => {
                    await onIframeLoaded(previewIframe);
                    resolve(previewIframe)
                };
                document.body.append(previewContainerRef.current);
                getPreviewContainerBody().append(previewIframe);
                return;
            }
            if (!isInEditPage(previewIframeRef.current)) {
                const previewIframe = previewIframeRef.current;
                previewIframe.src = defaultCmsUrl;
                previewIframe.onload = async () => {
                    await onIframeLoaded(previewIframe);
                    resolve(previewIframe)
                };
                return;
            }
            resolve(previewIframeRef.current);
        })

    }
    const getPreviewContainerBody = () => {
        return previewContainerRef.current.querySelector('.preview-iframe-container');
    }
    return (
        <AppContext.Provider value={{
            isLoading, setIsLoading,
            previewIframeRef,
            showPreviewDialog,

        }}>
            <div className='page-wrapper'>
                {isLoading && <Spinner />}
                {children}
                <div ref={previewContainerRef} className="modal" id='preview-modal' tabIndex={-1} >
                    <div className="modal-dialog modal-dialog-centered">
                        <div className="modal-content">
                            <div style={{ height: '80vh', overflow: 'auto' }} className='modal-body preview-iframe-container'>
                            </div>
                            <div className="modal-footer">
                                <Button variant="contained" className="btn btn-primary" data-bs-dismiss="modal">Close</Button>
                                <Button variant="outlined" className="btn btn-secondary open-new-tab">Open In New Tab</Button>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

        </AppContext.Provider>
    );
};

export const useAppContext = () => {
    const context = useContext(AppContext);
    if (!context) {
        throw new Error("useAppContext must be used within a AppContextProvider");
    }
    return context;
};
