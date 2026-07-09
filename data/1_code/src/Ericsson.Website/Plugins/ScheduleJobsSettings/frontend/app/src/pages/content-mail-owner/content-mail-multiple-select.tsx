
import { useFormContext } from "react-hook-form";
import { SelectTypeInfo } from "../../components/multiple-select/multiple-select-component";
import { PopupMultipleSelect, PopupMultipleSelectProps } from "../../components/multiple-select/popup-multiple-select";

export type MailSelectTypeProps = PopupMultipleSelectProps;
export const ContentOwnerMultipleSelect = (props: MailSelectTypeProps) => {
    const form = useFormContext();

    const onSelectContent = (selectedItems: SelectTypeInfo[]) => {
        if (props.fieldName) {
            form.setValue(props.fieldName, selectedItems.map(m => m.id));
        }
    }
    return <PopupMultipleSelect  {...props} onSaveTypes={onSelectContent} />
}