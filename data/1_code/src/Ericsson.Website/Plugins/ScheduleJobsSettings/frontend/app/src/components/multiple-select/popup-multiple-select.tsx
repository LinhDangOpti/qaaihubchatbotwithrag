import { Button, Dialog, DialogActions, DialogContent, Grid } from "@mui/material"

import { useEffect, useState } from "react";
import Textarea from '@mui/joy/Textarea';
import { MultipleSelectComponent, SelectTypeInfo, SelectTypeProps } from "../../components/multiple-select/multiple-select-component";

export type PopupMultipleSelectProps = SelectTypeProps & {
    selectedIds?: any[];
    onSaveTypes?: (selectedItems: SelectTypeInfo[]) => any;
    fieldName?: string;
}
export const PopupMultipleSelect = (props: PopupMultipleSelectProps) => {
    const { types, selectedIds, onSaveTypes = () => { } } = props;
    const [selectContent, setSelectContent] = useState(false);
    const onOpenSelect = () => {
        setSelectContent(true)
    }
    const onCloseSelect = () => {
        setSelectContent(false)
    }

    const [contentTypes, setContentTypes] = useState<SelectTypeInfo[]>([]);
    const items = types.filter(m => selectedIds?.includes(m.id))
    const [tempSelectItems, setTempSelectItems] = useState(items)
    const getValue = (items: SelectTypeInfo[]) => {
        const selectedItems = items.filter(t => t.isSelected);
        if (!selectedItems.length) {
            return "";
        }

        let value = "";
        selectedItems.forEach(item => {
            value += `, ${item.name}`;
        })
        return value.slice(1);
    }
    const onSelectChange = (s: SelectTypeInfo, v: boolean) => {
        let existedItem = tempSelectItems.find(m => m.id === s.id);
        if (existedItem) {
            existedItem.isSelected = v;
        } else {
            tempSelectItems.push({ ...s, isSelected: v })
        }
        setTempSelectItems(tempSelectItems)
    }

    const onSaveValue = () => {
        onCloseSelect();
        contentTypes.forEach(t => {
            t.isSelected = tempSelectItems.find(n => n.id === t.id)?.isSelected
        })
        onSaveTypes(contentTypes.filter(m => m.isSelected))
    }

    useEffect(() => {
        const typesWithState: SelectTypeInfo[] = [];
        types.forEach(type => {
            type.isSelected = selectedIds?.includes(type.id)
            typesWithState.push({ ...type, isSelected: selectedIds?.includes(type.id) });
        })
        setContentTypes(typesWithState);

    }, [selectedIds, types])
    return <>
        <Grid direction="row" container sx={{ zIndex: 1000 }} >
            <Grid item>
                {/* <FormLabel>Apply for page types</FormLabel> */}
                <Textarea
                    disabled
                    sx={{ color: "azure" }}
                    variant="outlined"
                    value={getValue(contentTypes)}

                ></Textarea></Grid>

            <Grid display="flex" justifyContent="center" justifyItems="center" alignItems="center" item>
                <Button sx={{ height: "50px" }} variant="outlined" onClick={() => onOpenSelect()}>...</Button>
            </Grid>
        </Grid>

        <Dialog onClose={onCloseSelect} open={selectContent}>
            <DialogContent sx={{ height: "90vh", maxHeight: 500, width: "500px" }}>
                <MultipleSelectComponent onSelectChange={onSelectChange} {...props} types={contentTypes}></MultipleSelectComponent>
            </DialogContent>
            <DialogActions>
                <Button sx={{ margin: "10px" }} variant="contained" onClick={onSaveValue}> Save</Button>
                <Button sx={{ margin: "10px" }} variant="outlined" onClick={() => {
                    onCloseSelect();
                }}> Cancel</Button>
            </DialogActions>
        </Dialog>
    </>
}