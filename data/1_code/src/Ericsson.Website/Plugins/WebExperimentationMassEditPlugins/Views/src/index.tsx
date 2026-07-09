import { createRoot } from 'react-dom/client';
import { ToastContainer, toast } from 'react-toastify';
import 'react-toastify/dist/ReactToastify.min.css';
import { ChangeEvent, FormEvent, StrictMode, useCallback, useEffect, useState } from 'react';

import './index.scss';
import ContentPageTree, { IContentPageTreeNode } from './ContentPageTree';
import { GenericResponseModel, WebExperimentationMassEditPluginSettings, getSettingsAsync, submitSettingsFormAsync } from './apis';

const App = () => {
    const [selectedPages, setSelectedPages] = useState<IContentPageTreeNode[]>([]);
    const [shouldEnable, setShouldEnable] = useState(false);
    const [notificationReceiverEmail, setNotificationReceiverEmail] = useState('');
    const onPageSelectionChanged = useCallback((selectedNodes: IContentPageTreeNode[]) => {
        console.log(selectedNodes);
        setSelectedPages(selectedNodes);
    }, []);

    const onShouldEnableCheckboxChange = (event: ChangeEvent<HTMLInputElement>) => {
        setShouldEnable(event.target.checked);
    };

    const loadSettingsAsync = () => {
        return getSettingsAsync().then(({ data }: GenericResponseModel<WebExperimentationMassEditPluginSettings>) => {
            if (!data) {
                return;
            }

            setSelectedPages(data.pageIds.map(pageId => ({ id: pageId, text: '' })));
            setShouldEnable(data.shouldEnable);
            setNotificationReceiverEmail(data.notificationReceiverEmail);
        });
    };

    useEffect(() => {
        toast.promise(loadSettingsAsync(), {
            pending: "Getting saved data...",
        });
    }, []);

    const onSettingsFormSubmit = useCallback((event: FormEvent) => {
        event.preventDefault();
        toast.promise(
            submitSettingsFormAsync(selectedPages.map(selectedPage => selectedPage.id), shouldEnable)
                .then((data: GenericResponseModel<null>) => {
                    const { message, isSuccess } = data || {};
                    if (isSuccess) {
                        return loadSettingsAsync();
                    }

                    throw `Some errors occurred. Reason: '${message || 'Unknown'}'.`;
                }),
            {
                pending: 'Saving settings...',
                error: {
                    render: ({ data }: { data: unknown }) => data,
                },
                success: 'Save successfully.',
            });
    }, [selectedPages, shouldEnable]);


    return (
        <div className="container-fluid">
            <div className='row'>
                <div className='col-md-6'>
                    <h4>Select pages you want to enable/disable web experimentation here</h4>
                    <div className='alert alert-info'>
                        Selected pages and all their descendants will be updated with selected settings.
                        <br />
                        1. This is a page to manage settings of the scheduled job. This page take does not affect the selected pages in any ways.
                        <br />
                        2. All selected pages AND their descendants will be updated when you start <a href='/EPiServer/EPiServer.Cms.UI.Admin/default#/ScheduledJobs/detailScheduledJob/6232b02c-860f-46fa-835f-a977446cf2ff' target='_blank' rel='noopener'>the scheduled job</a>.
                        <br />
                        3. After you save new settings, your email will be used as "Notification receiver email". Once the scheduled job finishes, it will send a notification to that email.
                    </div>
                    <ContentPageTree onSelectionChanged={onPageSelectionChanged} />
                </div>

                <div className='col-md-6'>
                    <div className='row me-3' style={{ position: 'fixed' }}>
                        <h4>Set new settings for the scheduled job here</h4>
                        <div className='alert alert-warning'>Please note that if selected pages have too many descendants, the process can take <strong>really</strong> long time to finish.</div>
                        <div className='col flex--column'>
                            <form onSubmit={onSettingsFormSubmit}>
                                <div className='row mb-3'>
                                    <label htmlFor="notificationReceiverEmail" className="col-sm-4 col-form-label">Notification receiver email</label>
                                    <div className="col-sm-8">
                                        <input type="text" readOnly className="form-control" disabled id="notificationReceiverEmail" value={notificationReceiverEmail} />
                                    </div>
                                </div>
                                <div className='row mb-3'>
                                    <div className="col">
                                        <input
                                            className="form-check-input me-2"
                                            type="checkbox"
                                            checked={shouldEnable}
                                            id="enableWebExperimentationCheckbox"
                                            onChange={onShouldEnableCheckboxChange}
                                        />
                                        <label className="form-check-label" htmlFor="enableWebExperimentationCheckbox">
                                            Enable web experimentation
                                        </label>
                                    </div>
                                </div>
                                {
                                    selectedPages.length > 0 &&
                                    <>
                                        <div>Selected pages</div>
                                        <ul>
                                            {selectedPages.map(selectedPage => <li key={selectedPage.id}>{selectedPage.id}: {selectedPage.text}</li>)}
                                        </ul>
                                    </>
                                }
                                <button className="btn btn-primary" type="submit">Save settings</button>
                            </form>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    );
};

const root = createRoot(document.getElementById('appRoot'));
root.render(
    <StrictMode>
        <App />
    </StrictMode>
);

const toastRoot = createRoot(document.getElementById('toastRoot'));
toastRoot.render(
    <StrictMode>
        <ToastContainer style={{ top: '80px' }} />
    </StrictMode>
);