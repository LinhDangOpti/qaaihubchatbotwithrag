import { jsx as _jsx, jsxs as _jsxs } from "react/jsx-runtime";
import * as classNames from 'classnames';
import { useDrop } from 'react-dnd';
import { NativeTypes } from 'react-dnd-html5-backend';
import './DragAndDropBox.css';
import { toast } from 'react-toastify';
import { getType } from "mime";
export const DragAndDropBox = ({ onFilesChange, multiple = false, isLoading, allowedExtensions }) => {
    const allowedMimeTypes = allowedExtensions.map(extension => getType(extension));
    const validateMimeType = (mimeTypes) => mimeTypes.every(mime => allowedMimeTypes.includes(mime));
    const [{ canDrop, isOver }, drop] = useDrop(() => ({
        accept: [NativeTypes.FILE],
        drop(item) {
            onFilesChange(item.files);
        },
        canDrop(item) {
            const draggingItems = Array.from(item.items);
            if (multiple && draggingItems.length !== 1) {
                return false;
            }
            const canDrop = !isLoading && validateMimeType(draggingItems.map(draggingItem => draggingItem.type));
            return canDrop;
        },
        collect: (monitor) => {
            return {
                isOver: monitor.isOver(),
                canDrop: monitor.canDrop(),
            };
        },
    }), [onFilesChange, multiple, isLoading, allowedMimeTypes, validateMimeType]);
    const onFieldChange = (e) => {
        const target = e.target;
        if (!target) {
            throw new Error('I have no idea why target is null. Check the event binding?');
        }
        const files = Array.from(target.files);
        if (validateFiles(files)) {
            onFilesChange(files);
        }
        else {
            toast.error(`File type is not supported. Only ${JSON.stringify(allowedExtensions)} are allowed.`);
        }
    };
    const validateFiles = (files) => {
        return validateMimeType(files.map(file => file.type));
    };
    const isActive = isOver && canDrop;
    const FILE_STR = multiple ? "files" : "a file";
    return (_jsx("div", { className: 'psp-dnd row', children: _jsx("div", { className: "row-12", children: _jsxs("label", { ref: drop, className: classNames('dnd-box', {
                    'dnd-box--hover': isOver,
                    'dnd-box--active': isActive,
                }), children: [isActive ? 'Release to drop' : `Drag ${FILE_STR} here or click to select ${FILE_STR}`, _jsx("input", { style: { display: 'none' }, multiple: multiple, type: 'file', accept: ".xlsx", onInput: onFieldChange, name: "plp-file" })] }) }) }));
};
