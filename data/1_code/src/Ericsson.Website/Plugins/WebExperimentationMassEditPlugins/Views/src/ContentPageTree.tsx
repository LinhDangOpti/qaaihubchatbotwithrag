import { useEffect, useRef } from "react";

export interface IContentPageTreeNode {
    id: string,
    text: string,
}

export interface IContentPageTreeProps {
    readonly onSelectionChanged: (selectedNodes: IContentPageTreeNode[]) => void,
}

declare global {
    interface JQuery {
        readonly eriPageTree: (args: unknown) => JQuery,
        jstree(command: "destroy"): JQuery,
        jstree(command: "get_node", nodeId: string): IContentPageTreeNode,
    }
}

/**
 * This component is a wrapper of eri-content-tree.js. See full dependencies in that files.
 */
const ContentPageTree = ({ onSelectionChanged }: IContentPageTreeProps) => {

    const rootRef = useRef(null);
    useEffect(() => {
        const $rootRef = $(rootRef.current);
        const $pageTree = $rootRef.eriPageTree({
            onSelectionChanged: function ({ selected }: { selected: string[] }) {
                const selectedNodes = selected.map((nodeId: string) => {
                    const node = $pageTree.jstree("get_node", nodeId);

                    return {
                        id: node.id,
                        text: node.text,
                    };
                });
                onSelectionChanged(selectedNodes);
            },
        });

        return () => {
            $rootRef.jstree("destroy");
        };
    }, [onSelectionChanged]);

    return (
        <div id="contentTree" ref={rootRef}></div>
    );
};

export default ContentPageTree;