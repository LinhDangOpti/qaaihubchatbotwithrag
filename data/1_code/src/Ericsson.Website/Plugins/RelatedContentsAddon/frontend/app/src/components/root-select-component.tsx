/* eslint-disable @typescript-eslint/no-empty-function */
import {
    useEffect,
    useState,
} from 'react';

import {
    ContentDataModel,
    ContentInfo,
} from '../models/common';
import { ContentApiHelper } from '../utils/apis/content-api-helper';
import {
    ItemDetail,
    SelectCmsTree,
} from './common';

export type RootInfoProps = {
    id: string,
    name: string;
    onSelectNode?: (node: ItemDetail | undefined) => any;
}
export const RootSelectComponent = (props: RootInfoProps) => {
    const { id, name, onSelectNode = () => { } } = props;
    const [rootInfo, setRootInfo] = useState<ContentInfo>({ name: "Root", id: "1" });
    const [contentData, setContentData] = useState<ContentDataModel>();
    const getSelectedDetail = async (contentId: string) => {
        const data = await ContentApiHelper.getContentData(contentId);
        setContentData(data);
    }
    useEffect(() => {
        const info = { id: id, name: name } as ContentInfo;
        setRootInfo(info)
    }, [id, name])
    useEffect(() => {
        getSelectedDetail(rootInfo.id);
    }, [rootInfo])
    return <div className="content-tree-selector">
        <div className='selector-info'>
            <ul className="selector-input">
                {contentData && <>
                    <li>
                        <span>Url:
                            <strong>
                                <a href={contentData.publicUrl}>{contentData.name} - {contentData.contentLink}</a>
                            </strong>
                        </span>
                    </li>
                </>}
                {!contentData && <li>No item is selected!</li>}
            </ul>
        </div>

        <div>
            <SelectCmsTree onSelectNode={(node) => {
                if (node) {
                    setRootInfo(node);
                    onSelectNode(node);
                }

            }} openNode={rootInfo as ItemDetail}></SelectCmsTree>
        </div>

    </div>
}
