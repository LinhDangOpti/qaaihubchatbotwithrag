import { useState } from "react";
import { Grid, TextField } from "@mui/material";
import FormLabel from '@mui/material/FormLabel';
import { useFormContext } from "react-hook-form";
type ItemValidator = {
    label: string, name: string,
    defaultValue?: string,
    error?: string;
    hasError?: boolean;
    onChange?: (value: string, name?: string) => any;
    validateFunc?: (value: string) => string;
    additionalConfig?: any;
    delayValidate?: number;
    heading?: string;
    forceValidate?: boolean;
}
export const InputWithValidate = ({ additionalConfig = {},
    heading, label, name,
    defaultValue, delayValidate = 1000,
    onChange = () => { }, validateFunc = () => "" }: ItemValidator) => {
    const [timerId, setTimerId] = useState<NodeJS.Timeout>();
    const { register, setError, clearErrors, getFieldState } = useFormContext();
    const [fieldState, setFieldState] = useState(getFieldState(name));

    const onAddedMailChange = (value: string, notify = true) => {
        if (timerId) {
            clearTimeout(timerId);
        }
        let timer = setTimeout(() => {
            if (notify) {
                onChange(value, name);
            }
            valiator(value)
        }, delayValidate);

        setTimerId(timer)

    }
    const valiator = (e: any) => {
        const message = validateFunc(e)
        if (message) {
            setError(name, { message: message, type: "onChange" });
            setFieldState({ ...fieldState, invalid: true, error: { message: message, type: "onChange" } })
            return false;
        }
        setFieldState({ ...fieldState, invalid: false })
        clearErrors(name);
        return true;
    }
    return <Grid direction={"column"} container sx={{}}>
        {heading && <Grid item>{heading}</Grid>}
        <Grid item>
            <TextField
                label={label}
                fullWidth
                error={fieldState.invalid}
                variant="outlined"
                defaultValue={defaultValue}
                {...register(name, {
                    onChange: (e) => onAddedMailChange(e.target.value),
                    validate: (e, v) => {
                        return valiator(e)
                    },

                })}
                {...additionalConfig}
            />
        </Grid>
        <Grid item>
            {fieldState.invalid && <FormLabel classes={{ root: "label-error-message-root" }} className="error-message">{fieldState.error?.message}</FormLabel>}
        </Grid>
    </Grid>


}
export type MailValidatorProps = ItemValidator & {
    compareToField?: string;
    allowEmpty?: boolean;
}
export const MailWithValidate = ({ compareToField, allowEmpty, heading, forceValidate = true, label, name, defaultValue, onChange = () => { } }: MailValidatorProps) => {
    const { getValues } = useFormContext();
    const validateFunc = (e: any) => {
        if (e === "" && allowEmpty) {
            return "";
        }

        if (!new RegExp("^[\\w-\\.]+@ericsson.com$").test(e)) {
            return "Email is not valid, must belong to Ericsson group";
        }
        if (compareToField) {

            const compareData = getValues(compareToField);
            if (compareData?.toLocaleLowerCase() === e.toLocaleLowerCase()) {
                return "The new email cannot be the same as the old email"
            }
        }
        return "";
    }
    return <InputWithValidate
        forceValidate={forceValidate}
        heading={heading}
        defaultValue={defaultValue}
        error=""
        label={label} name={name}
        additionalConfig={{ type: "email" }}
        validateFunc={validateFunc}
        onChange={onChange}
    />
}


