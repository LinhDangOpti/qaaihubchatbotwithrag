/* eslint-disable @typescript-eslint/no-empty-function */
import { useState } from 'react';

import {
    Button,
    Dialog,
    DialogActions,
    DialogContent,
} from '@mui/material';

export type ModalProps = {
    onSubmit?: () => any,
    onCancel?: () => any,
    onClose: () => any,
    isShowing: boolean;
    children: any
}
export const Modal = (props: ModalProps) => {
    const { onSubmit = () => { }, onCancel = () => { }, isShowing, children } = props;
    const [internalShowing, setInternalShowing] = useState(isShowing);
    const onCloseSelect = () => {
        setInternalShowing(false)
    }
    const internalSubmit = () => {
        onCloseSelect();
        onSubmit()
    }
    const internalCancel = () => {
        onCloseSelect();
        onCancel();
    }
    return <>

        <Dialog sx={{ minWidth: "100vw" }} PaperProps={{ sx: { minWidth: "100vw", height: "100vh" } }} open={internalShowing}>
            <DialogContent sx={{ height: "100vh", maxHeight: 1200 }}>
                <div className='form-group' style={{ marginTop: "10px" }}>
                    {children}
                </div>
            </DialogContent>
            <DialogActions>
                <div>
                    <Button sx={{ margin: "10px" }} variant="contained" onClick={internalSubmit}>Save</Button>
                    <Button sx={{ margin: "10px" }} variant="outlined" onClick={internalCancel}>Cancel</Button>
                </div>
            </DialogActions>

        </Dialog></>
}