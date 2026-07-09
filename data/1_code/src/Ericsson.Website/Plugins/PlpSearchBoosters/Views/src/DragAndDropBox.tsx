import * as classNames from 'classnames';
import type { FC, FormEvent } from 'react';
import type { DropTargetMonitor } from 'react-dnd';
import { useDrop } from 'react-dnd';
import { NativeTypes } from 'react-dnd-html5-backend';
import './DragAndDropBox.css';
import { toast } from 'react-toastify';
import { getType } from "mime";

export interface DragAndDropBoxProps {
    onFilesChange: (files: File[]) => void;

    /**
     * Set this to tell should the component allow selecting multiple files. Default to false.
     */
    multiple?: boolean;

    /**
     * Flag the loading state of this component. If isLoading = true, some actions will be disabled like dropping files and changing files.
     */
    isLoading: boolean;

    /**
     * Contains file extensions without the dot(.) character.
     */
    allowedExtensions: string[];
}

export interface DndDragObject {
    files: File[],
    items: DataTransferItemList,
    dataTransfer: DataTransfer;
}

export const DragAndDropBox: FC<DragAndDropBoxProps> = ({ onFilesChange, multiple = false, isLoading, allowedExtensions }: DragAndDropBoxProps) => {
    const allowedMimeTypes = allowedExtensions.map(extension => getType(extension));
    const validateMimeType = (mimeTypes: string[]) => mimeTypes.every(mime => allowedMimeTypes.includes(mime));

    const [{ canDrop, isOver }, drop] = useDrop(
        () => ({
            accept: [NativeTypes.FILE],
            drop(item: { files: File[] }) {
                onFilesChange(item.files);
            },
            canDrop(item: DndDragObject) {
                const draggingItems = Array.from(item.items);
                if (multiple && draggingItems.length !== 1) {
                    return false;
                }

                const canDrop = !isLoading && validateMimeType(draggingItems.map(draggingItem => draggingItem.type));
                return canDrop;
            },
            collect: (monitor: DropTargetMonitor) => {
                return {
                    isOver: monitor.isOver(),
                    canDrop: monitor.canDrop(),
                };
            },
        }),
        [onFilesChange, multiple, isLoading, allowedMimeTypes, validateMimeType]);

    const onFieldChange = (e: FormEvent<HTMLInputElement>) => {
        const target = (e.target as HTMLInputElement);
        if (!target) {
            throw new Error('I have no idea why target is null. Check the event binding?');
        }

        const files: File[] = Array.from(target.files);
        if (validateFiles(files)) {
            onFilesChange(files);
        } else {
            toast.error(`File type is not supported. Only ${JSON.stringify(allowedExtensions)} are allowed.`);
        }
    };


    const validateFiles = (files: File[]) => {
        return validateMimeType(files.map(file => file.type));
    };

    const isActive = isOver && canDrop;
    const FILE_STR = multiple ? "files" : "a file";
    return (
        <div className='psp-dnd row'>
            <div className="row-12">
                <label
                    ref={drop}
                    className={classNames(
                        'dnd-box',
                        {
                            'dnd-box--hover': isOver,
                            'dnd-box--active': isActive,
                        },
                    )}
                >
                    {isActive ? 'Release to drop' : `Drag ${FILE_STR} here or click to select ${FILE_STR}`}

                    <input
                        style={{ display: 'none' }}
                        multiple={multiple}
                        type='file'
                        accept=".xlsx"
                        onInput={onFieldChange}
                        name="plp-file" />
                </label>
            </div>
        </div>
    );
};
