export interface SsoConfiguration {
    clientId: string;
    tenantId: string;
    scopes: string[];
    authority: string;
    redirectUri: string;
}