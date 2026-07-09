/* eslint-disable @typescript-eslint/no-empty-function */
import * as React from 'react';
import Snackbar from '@mui/material/Snackbar';
import IconButton from '@mui/material/IconButton';
import CloseIcon from '@mui/icons-material/Close';

export type NotificationBarProps = {
    message?: string;
    open?: boolean;
    duration?: number;
    oncClose?: () => any;
}
export default function NotificationBar({ message, open = true, oncClose = () => { }, duration = 3000 }: NotificationBarProps) {
    const [isOpen, setIsOpen] = React.useState(open);

    const handleClose = (event: React.SyntheticEvent | Event, reason?: string) => {
        if (reason === 'clickaway') {
            return;
        }
        oncClose();
        setIsOpen(false);
    };

    const action = (
        <React.Fragment>
            <IconButton
                size="small"
                aria-label="close"
                color="inherit"
                onClick={handleClose}
            >
                <CloseIcon fontSize="small" />
            </IconButton>
        </React.Fragment>
    );
    if (!message) {
        return <></>
    }
    return (
        <div>
            <Snackbar
                open={isOpen}
                autoHideDuration={duration}
                onClose={handleClose}
                message={message}
                action={action}
            />
        </div>
    );
}