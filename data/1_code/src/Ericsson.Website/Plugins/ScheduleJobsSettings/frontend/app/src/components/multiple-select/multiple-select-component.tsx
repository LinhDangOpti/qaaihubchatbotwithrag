import { Grid, FormControlLabel, Checkbox } from "@mui/material";

export type SelectTypeInfo = {
    isSelected?: boolean;
    name: string;
    id: number | string;
}
export type SelectTypeProps = {
    types: SelectTypeInfo[];
    onSelectChange?: (item: SelectTypeInfo, value: boolean) => any;
    classes?: string;
}
export const MultipleSelectComponent = (props: SelectTypeProps) => {
    const { types, classes = "", onSelectChange = () => { } } = props;
    const onInternalChange = (item: SelectTypeInfo, value: boolean) => {
        onSelectChange(item, value);
    }
    return <>
        <Grid container className={classes} columns={3} width={500}>
            {types.map((t, i) => {
                return <Grid item width={300}>
                    <FormControlLabel key={i} control={<Checkbox
                        defaultChecked={t.isSelected}
                        value={t.id}
                        onChange={(e, v) => onInternalChange(t, v)}

                    />} label={t.name} /></Grid>
            })}
        </Grid>

    </>
}