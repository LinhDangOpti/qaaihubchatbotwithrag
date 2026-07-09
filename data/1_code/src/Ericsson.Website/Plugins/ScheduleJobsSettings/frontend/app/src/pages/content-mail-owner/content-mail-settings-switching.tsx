import { Checkbox, FormControlLabel, FormGroup, FormLabel } from "@mui/material"
import { ContentOwnerMailDds, PageMailConfig } from "../../models/content-owner-mail/content-owner-setting"
import { MailWithValidate } from "./content-mail-component";
import { RootSelectComponent } from "./content-mail-root-select";
import { ContentOwnerMultipleSelect } from "./content-mail-multiple-select";
import { useFormContext, useWatch } from "react-hook-form";

export type SwitchMailOwnerProps = {
    pageConfig: PageMailConfig
}
export const SwitchContentOwnerSetting = (props: SwitchMailOwnerProps) => {
    const { register, control } = useFormContext<ContentOwnerMailDds>();
    const { pageConfig } = props;
    const config = useWatch({ control: control, name: "switchMailOwnerConfig" });
    const customColor = '#0d6efd';

    return <>
        <FormGroup>
            <MailWithValidate
                label="Old Mail"
                allowEmpty={true}
                defaultValue={config.oldMail}
                name={"switchMailOwnerConfig.oldMail"} />
        </FormGroup>

        <FormGroup>
            <MailWithValidate
                compareToField={"switchMailOwnerConfig.oldMail"}
                label="New Mail"
                defaultValue={config.newMail}
                name={"switchMailOwnerConfig.newMail"} />
        </FormGroup>

        <FormGroup>
            <FormControlLabel control={<Checkbox
                checked={config.applyForMasterVersion}
                {...register("switchMailOwnerConfig.applyForMasterVersion")}
                sx={{
                    '&.Mui-checked': {
                        color: '#0d6efd',
                    },
                }}
            />} label="Apply for master version" />
        </FormGroup>

        <FormGroup>
            <FormControlLabel control={<Checkbox
                checked={config.applyForLanguageVersion}
                {...register("switchMailOwnerConfig.applyForLanguageVersion")}
                sx={{
                    '&.Mui-checked': {
                        color: '#0d6efd',
                    },
                }}
            />} label="Apply for languages version" />
        </FormGroup>

        <FormGroup>
            <FormLabel>Config page templates</FormLabel>
            <ContentOwnerMultipleSelect fieldName={"switchMailOwnerConfig.contentTypeIds"}
                types={pageConfig.contentTypes}
                selectedIds={config.contentTypeIds} />
        </FormGroup>

        <FormGroup>
            <RootSelectComponent name={config.rootName}
                id={config?.rootId} rootFieldId="switchMailOwnerConfig.rootId" rootFieldName="switchMailOwnerConfig.rootName" />

            <FormControlLabel control={<Checkbox
                checked={config.includeSubItems}
                {...register("switchMailOwnerConfig.includeSubItems")}
                sx={{
                    '&.Mui-checked': {
                        color: '#0d6efd',
                    },
                }}
            />} label="Include Sub Items" />
        </FormGroup>

    </>
}