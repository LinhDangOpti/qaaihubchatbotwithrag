import { Button, DialogActions, FormGroup } from "@mui/material";
import DialogContent from '@mui/material/DialogContent';
import { useRef, useState } from "react";
import Dialog from '@mui/material/Dialog';
import CmsTreeView from "./content-tree";
import { ItemDetail } from "../tree-view/tree-view";
export type TreeConfigProps = {
    cssClasses?: string;
    openNode?: ItemDetail;
    onSelectNode?: (node: ItemDetail | undefined) => any;
}

export const SelectCmsTree = (props: TreeConfigProps) => {
    // eslint-disable-next-line @typescript-eslint/no-empty-function
    const { onSelectNode = () => { }, openNode } = props;
    const [selectContent, setSelectContent] = useState(false);
    const [selectNode, setSelectNode] = useState(openNode);
    const [showError, setShowError] = useState(false);
    const dialogContentRef = useRef(null);

    const onOpenSelect = () => {
        setSelectContent(true)
    }
    const onCloseSelect = () => {
        setSelectContent(false)
    }
    const onSaveSelectNode = () => {
        if (!selectNode) {
            setShowError(true);
            window.scroll({ top: 0, behavior: "smooth" })
            setTimeout(() => {
                setShowError(v => false);
            }, 500);
            return;
        }
        onCloseSelect();
        onSelectNode(selectNode);
    }
    const onTreeLoaded = () => {
        if (openNode) {
            const activeNode = document.querySelector(`#tree-item-id-${openNode?.id}`);
            if (activeNode) {
                const scrollOffset = activeNode.getBoundingClientRect().y - 300;
                setTimeout(() => {
                    (dialogContentRef.current as any).scroll({ left: 0, top: scrollOffset });

                }, 250);
            }

        }

    }
    return <div className="tree-selector">

        <Button sx={{ height: "50px" }} variant="outlined" onClick={() => onOpenSelect()}>...</Button>
        <Dialog sx={{ minWidth: "90vw" }} PaperProps={{ sx: { minWidth: "50vw" } }} onClose={onCloseSelect} open={selectContent}>
            <DialogContent ref={dialogContentRef} sx={{ height: "90vh", maxHeight: 1200 }}>
                <div style={{ position: "fixed" }}>

                    {showError && <div className="error-area">
                        <p>Content Root must be selected</p>
                    </div>}
                </div>
                <FormGroup style={{ marginTop: "10px" }}>
                    <CmsTreeView scrollToActive={false} onTreeLoaded={onTreeLoaded} activeId={openNode?.id} onSelectNode={(node) => {
                        setSelectNode(node);
                    }}></CmsTreeView>
                </FormGroup>

            </DialogContent>
            <DialogActions>
                <div>
                    <Button sx={{ margin: "10px" }} variant="contained" onClick={onSaveSelectNode}>Save</Button>
                    <Button sx={{ margin: "10px" }} variant="outlined" onClick={onCloseSelect}>Cancel</Button>
                </div>
            </DialogActions>

        </Dialog>
    </div>

}