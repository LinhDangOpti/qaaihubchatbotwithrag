/* eslint-disable @typescript-eslint/no-empty-function */
import { useEffect, useState } from "react";
import { Grid, TextField } from "@mui/material"
import { ItemDetail } from "../../components/common/tree-view/tree-view";
import { ContentInfo } from "../../models/common";
import { SelectCmsTree } from "../../components/common/content-tree";
export type RootInfoProps = {
    id: string,
    name: string;
    onSelectNode?: (node: ItemDetail | undefined) => any;
}
export const RootSelectComponent = (props: RootInfoProps) => {
    const { id, name, onSelectNode = () => { } } = props;
    const [rootInfo, setRootInfo] = useState<ContentInfo>({ name: "Root", id: "1" })
    useEffect(() => {
        const info = { id: id, name: name } as ContentInfo;
        setRootInfo(info)
    }, [id, name])
    return <div className="content-tree-selector">
        <Grid direction="row" container sx={{ zIndex: 1000 }} >
            <Grid item>
                <TextField
                    className="selector-input"
                    disabled
                    label="Root Content Id"
                    required
                    sx={{

                        '& .Mui-disabled': { border: "none" },
                    }}
                    value={`${rootInfo.name} - ${rootInfo.id}`}
                ></TextField>
            </Grid>

            <Grid display="flex" justifyContent="center" justifyItems="center" alignItems="center" item>
                <SelectCmsTree onSelectNode={(node) => {
                    if (node) {
                        setRootInfo(node);
                        onSelectNode(node);
                    }

                }} openNode={rootInfo as ItemDetail}></SelectCmsTree>
            </Grid>
        </Grid>


    </div>
}
