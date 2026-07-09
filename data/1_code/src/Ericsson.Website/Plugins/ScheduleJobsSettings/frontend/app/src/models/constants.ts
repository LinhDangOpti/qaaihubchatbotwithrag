import { ContentOwnerSettingPage } from "../pages/content-mail-owner";

export const PageRouter: RouterModel[] = [
    {
        router: "content-mail-owner",
        name: "Content Mail Owner",
        Component: ContentOwnerSettingPage,
        isDefault: true
    }
]

export type RouterModel = {
    name: string;
    router: string;
    icon?: React.ReactNode;
    Component: (props: any) => JSX.Element;
    isDefault?: boolean;
}