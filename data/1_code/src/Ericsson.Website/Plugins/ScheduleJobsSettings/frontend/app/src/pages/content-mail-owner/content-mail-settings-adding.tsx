import { Checkbox, FormControlLabel, FormGroup, FormLabel } from "@mui/material"
import { ContentOwnerMailDds, PageMailConfig } from "../../models/content-owner-mail/content-owner-setting"

import { MailWithValidate } from "./content-mail-component";
import { useFormContext, useWatch } from "react-hook-form";
import { RootSelectComponent } from "./content-mail-root-select";
import { ContentOwnerMultipleSelect } from "./content-mail-multiple-select";
export type AddContentOwnerSettingProps = {
    pageConfig: PageMailConfig
}
export const AddContentOwnerSetting = (props: AddContentOwnerSettingProps) => {
    const { pageConfig } = props;
    const { register, control } = useFormContext<ContentOwnerMailDds>();
    const config = useWatch({ control: control, name: "addMailOwnerConfig" });
    return <>
        <FormGroup>
            <MailWithValidate
                label="Added new Mail"
                defaultValue={config.newMail}
                name={"addMailOwnerConfig.newMail"} />
        </FormGroup>

        <FormGroup>
            <FormControlLabel control={<Checkbox
                checked={config.applyForMasterVersion}
                {...register("addMailOwnerConfig.applyForMasterVersion")}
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
                {...register("addMailOwnerConfig.applyForLanguageVersion")}
                sx={{
                    '&.Mui-checked': {
                        color: '#0d6efd',
                    },
                }}
            />} label="Apply for languages version" />
        </FormGroup>

        <FormGroup>
            <FormLabel>Config page templates</FormLabel>
            <ContentOwnerMultipleSelect fieldName={"addMailOwnerConfig.contentTypeIds"}
                types={pageConfig.contentTypes}
                selectedIds={config.contentTypeIds} />
        </FormGroup>

        <FormGroup>
            <RootSelectComponent name={config.rootName}
                id={config?.rootId} rootFieldId="addMailOwnerConfig.rootId" rootFieldName="addMailOwnerConfig.rootName" />

            <FormControlLabel control={<Checkbox
                checked={config.includeSubItems}
                {...register("addMailOwnerConfig.includeSubItems")}
                sx={{
                    '&.Mui-checked': {
                        color: '#0d6efd',
                    },
                }}
            />} label="Include Sub Items" />
        </FormGroup>

    </>
}