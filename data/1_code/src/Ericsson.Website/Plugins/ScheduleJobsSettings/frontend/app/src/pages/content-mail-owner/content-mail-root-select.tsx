import { useEffect, useState } from "react";
import { Grid, TextField } from "@mui/material"
import { ContentInfo, JobMode } from "../../models/content-owner-mail/content-owner-setting"

import { useFormContext } from "react-hook-form";
import { getPropertyByJobMode } from "./utils";

import { SelectCmsTree } from "../../components";
import { ItemDetail } from "../../components/tree-view/tree-view";
export type RootInfoProps = {
    id: string,
    name: string;
    rootFieldName: string;
    rootFieldId: string;
    onSelectNode?: (node: ItemDetail | undefined) => any;
}
export const RootSelectComponent = (props: RootInfoProps) => {
    const { id, name, rootFieldName, rootFieldId, onSelectNode = () => { } } = props;
    const [rootInfo, setRootInfo] = useState<ContentInfo>({ name: "Root", id: "1" })
    const { register, setValue } = useFormContext();
    useEffect(() => {
        const info = { id: id, name: name } as ContentInfo;
        setRootInfo(info)
    }, [id, name])
    return <>
        <Grid direction="row" container sx={{ zIndex: 1000 }} >
            <Grid item>
                <TextField
                    disabled
                    label="Root Content Id"
                    required
                    sx={{

                        '& .Mui-disabled': { border: "none", },
                    }}
                    value={`${rootInfo.name} - ${rootInfo.id}`}
                ></TextField>
            </Grid>

            <Grid display="flex" justifyContent="center" justifyItems="center" alignItems="center" item>
                <SelectCmsTree onSelectNode={(node) => {
                    if (node) {
                        setValue(rootFieldId, node?.contentLink);
                        setValue(rootFieldName, node?.name);
                        setRootInfo(node);
                        onSelectNode(node);
                    }

                }} openNode={rootInfo as ItemDetail}></SelectCmsTree>
            </Grid>
        </Grid>


    </>
}
