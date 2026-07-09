import {Box, Button, FormGroup, Grid} from "@mui/material";
import {PageConfig} from "../../models/common";
import React, {useEffect, useRef, useState} from "react";
import {
    AddMailOwner,
    ContentMailPageData,
    ContentOwnerMailDds,
    JobMode,
    PageMailConfig,
    SwitchMailOwner
} from "../../models/content-owner-mail/content-owner-setting";
import {getSettings, postData} from "../../utils/apis/api-helper";
import MenuItem from '@mui/material/MenuItem';
import {TextField} from "@mui/material";
import NotificationBar from "../../components/notifications/notification-bar";
import FormControl from '@mui/material/FormControl';
import FormLabel from '@mui/material/FormLabel';
import {AddContentOwnerSetting} from "./content-mail-settings-adding";
import {SwitchContentOwnerSetting} from "./content-mail-settings-switching";
import {Form, FormProvider, useForm} from "react-hook-form";
import {Textarea} from "@mui/joy";
import LinearProgress from '@mui/material/LinearProgress';
import {delayTime} from "../../utils/common-helper";

const pageConfig = {
    basePagePath: "api/content-mail-owner",
    getApi: "",
    postApi: "save"
} as PageConfig;

const defaultSettings: ContentOwnerMailDds = {
    addMailOwnerConfig: {
        contentTypeIds: [],
        newMail: "",
        rootId: "1",
        disable: false,
        rootName: "Root",
        applyForLanguageVersion: false,
        applyForMasterVersion: false,
        includeSubItems: false
    },
    jobMode: JobMode.Add,
    switchMailOwnerConfig: {
        contentTypeIds: [],
        newMail: "",
        oldMail: "",
        rootId: "1",
        disable: false,
        rootName: "Root",
        applyForLanguageVersion: false,
        applyForMasterVersion: false,
        includeSubItems: false
    }

}


const defaultPageData = {
    settings: defaultSettings,
    config: {
        contentTypes: [],
        languages: []
    }
} as ContentMailPageData;
export const ContentOwnerSettingPage = () => {
    const [summryMessage, setSummaryMessage] = useState("");
    const [notificationMessage, setNotificationMessage] = useState<string>();
    const [showLoading, setShowLoading] = useState(false);
    const errorAreaRef = useRef<HTMLDivElement>(null);

    const forms = useForm<ContentOwnerMailDds>();
    const [pageSettingsConfig, setPageSettingsConfig] = useState<PageMailConfig>(defaultPageData.config);
    const {trigger, register} = forms;

    const jobMode = forms.watch("jobMode");
    useEffect(() => {
        getSettings<ContentMailPageData>(pageConfig).then(apiData => {
            if (apiData.isSuccess && apiData.data) {
                forms.reset(apiData.data.settings);
                setPageSettingsConfig(apiData.data.config);
            } else {
                setSummaryMessage(apiData.errorMessage ?? "");
            }
        })
    }, [forms])

    const onFormSubmit = async (form: any) => {
        setShowLoading(true);
        setSummaryMessage("");

        const formData = form.data as ContentOwnerMailDds;
        const apiPath = 'api/content-mail-owner';
        const updateResult =
            formData.jobMode === JobMode.Add
                ? await postData<AddMailOwner>(`${apiPath}/save-add-mail-settings`, formData.addMailOwnerConfig || {})
                : await postData<SwitchMailOwner>(`${apiPath}/save-switch-mail-settings`, formData.switchMailOwnerConfig || {});

        await delayTime(1000);

        setShowLoading(false);

        if (updateResult.isSuccess) {
            setNotificationMessage("Save settings successfully!");
        } else {
            window.scrollTo(0, 0);
            setNotificationMessage(updateResult.errorMessage ?? "");
        }
    }

    const Heading = (title: string) => {
        return <FormLabel sx={{fontSize: "15px", fontStyle: "italic", color: "Highlight"}}
                          className="heading form-heading"> {title}</FormLabel>
    }

    const renderSettingView = (heading: string, content: React.ReactNode) => {
        return <>
            <Grid item>
                {heading && <Grid item>
                    <FormControl>
                        {Heading(heading)}
                    </FormControl>
                </Grid>}
                <Grid item>
                    {content}
                </Grid>
            </Grid>
        </>
    }
    const renderApiError = () => {
        return summryMessage && renderSettingView("Save settings error", <div style={{color: "red"}}
                                                                              className={"form_summary-error"}>
            <Textarea
                ref={errorAreaRef}
                disabled
                sx={{color: "red"}}
                variant="outlined"
                value={summryMessage}

            ></Textarea>
        </div>)
    }
    const onJobModeChange = (e: any) => {
        forms.setValue("jobMode", e.target.value)
    }

    const resetForm = () => {
        if (jobMode === JobMode.Add) {
            // forms.reset({ ...defaultPageData.settings, jobMode: forms.getValues("jobMode") })
            forms.setValue("addMailOwnerConfig", defaultPageData.settings.addMailOwnerConfig)
            forms.clearErrors("addMailOwnerConfig");
        } else {
            forms.setValue("switchMailOwnerConfig", defaultPageData.settings.switchMailOwnerConfig)
            forms.clearErrors("switchMailOwnerConfig");
        }

    }
    return <FormProvider {...forms}>
        <Box
            component="div"
            className={"form"}

            sx={{
                padding: "50px",
                '& .MuiTextField-root': {m: 1, width: '600px'},
                '& .MuiTextarea-root': {m: 1, width: '600px', maxHeight: '150px', minHeight: '100px'},
                '& .MuiFormGroup-root': {m: 1, marginTop: '10px'},
            }}
        >
            <br></br>
            <Form onSubmit={(e) => {
                onFormSubmit(e)
            }
            }>


                {notificationMessage &&
                    <NotificationBar oncClose={() => setNotificationMessage("")} message={notificationMessage}/>}

                <>
                    <Grid container rowGap={3} direction="column">
                        {renderApiError()}
                        {summryMessage && renderSettingView("Save settings error", <div style={{color: "red"}}
                                                                                        className={"form_summary-error"}>
                            <Textarea
                                ref={errorAreaRef}
                                disabled
                                sx={{color: "red"}}
                                variant="outlined"
                                value={summryMessage}

                            ></Textarea>
                        </div>)}
                        {renderSettingView("Config job mode", <FormGroup>
                            <TextField
                                select
                                fullWidth
                                classes={{root: "select-job-mode"}}
                                label="Select job mode"
                                helperText='Select "Add content owner" to add an email address to all pages in a section - with or without language versions.
                                                Select "Switch content owner" to switch from an email address to another OR from empty to an email address.'
                                {...register("jobMode")}
                                value={jobMode ?? JobMode.Add}
                                onChange={v => onJobModeChange(v)}
                                sx={{width: "20px"}}
                            >
                                <MenuItem value={JobMode.Add}>Add content owner</MenuItem>
                                <MenuItem value={JobMode.Switch}>Switch content owner</MenuItem>
                            </TextField>
                        </FormGroup>)}
                        {jobMode === JobMode.Add
                            ? renderSettingView("Config settings for Add content owner", <AddContentOwnerSetting
                                pageConfig={pageSettingsConfig}/>)
                            : jobMode === JobMode.Switch ? renderSettingView("Config settings for Switch content owner",
                                    <SwitchContentOwnerSetting pageConfig={pageSettingsConfig}/>)
                                : <></>}

                        <Grid item>
                            {showLoading ? <Box sx={{width: '100%'}}>
                                    <LinearProgress/>
                                </Box> :
                                <Grid container columnGap={3}>
                                    <Button sx={{textTransform: "none", bgcolor: "#0d6efd"}} variant="contained" color="primary"
                                            type="submit">Save</Button>
                                    <Button sx={{textTransform: "none", bgcolor: "#6c757d", color: "white"}}
                                            onClick={resetForm} variant="contained" color="inherit"
                                            type="button">Reset</Button></Grid>}</Grid>

                    </Grid>

                </>
            </Form>

        </Box>

    </FormProvider>
}
