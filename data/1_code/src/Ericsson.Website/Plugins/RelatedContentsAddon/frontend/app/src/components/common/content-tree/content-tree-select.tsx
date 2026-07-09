import {
    useRef,
    useState,
} from 'react';

import {
    Button,
    DialogActions,
} from '@mui/material';
import Dialog from '@mui/material/Dialog';
import DialogContent from '@mui/material/DialogContent';

import CommonCmsTreeView, { ItemDetail } from '../tree-view/tree-view';

export type TreeConfigProps = {
    cssClasses?: string;
    openNode?: ItemDetail;
    onSelectNode?: (node: ItemDetail | undefined) => any;
}

export const SelectCmsTree = (props: TreeConfigProps) => {
    // eslint-disable-next-line @typescript-eslint/no-empty-function
    const { onSelectNode = () => { }, openNode = { id: "1", name: "Root" } as ItemDetail } = props;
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

        <button className='common-button' onClick={() => onOpenSelect()}>...</button>
        <Dialog sx={{ minWidth: "60vw" }} PaperProps={{ sx: { minWidth: "60vw", height: "60vh" } }} onClose={onCloseSelect} open={selectContent}>
            <DialogContent ref={dialogContentRef} sx={{ height: "60vh", maxHeight: 1200 }}>
                <div style={{ position: "fixed" }}>

                    {showError && <div className="error-area">
                        <p>Content Root must be selected</p>
                    </div>}
                </div>
                <div className='form-group' style={{ marginTop: "10px" }}>
                    <CommonCmsTreeView scrollToActive={false} onTreeLoaded={onTreeLoaded} onSelectNode={(node) => {
                        setSelectNode(node);
                    }}></CommonCmsTreeView>
                </div>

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