namespace Ericsson.Core.WebApi.Graph
{
    /// <summary>
    /// Constants for claim types.
    /// </summary>
    public static class ClaimConstants
    {
        public const string Name = "name";
        public const string ObjectId = "http://schemas.microsoft.com/identity/claims/objectidentifier";
        public const string Oid = "oid";
        public const string PreferredUserName = "preferred_username";
        public const string TenantId = "http://schemas.microsoft.com/identity/claims/tenantid";
        public const string Tid = "tid";
        // Older scope claim
        public const string Scope = "http://schemas.microsoft.com/identity/claims/scope";
        // Newer scope claim
        public const string Scp = "scp";
        public const string Roles = "roles";

        public const string HasEBizAccess = "HasEBizAccess";
        public const string Signum = "Signum";
        public const string OriginalUsername = "OriginalUsername";

        public const string Country = "Country";
        public const string Company = "Organization Name";
        public const string CustomerEmail = "EmailAddress";

        public const string PortalAccountId = "PortalAccountId";
        public const string PortalAccountName = "PortalAccountName";
        public const string HasSubmittedHiddenEmailForm = "HasSubmittedHiddenEmailForm";
        public const string PortalProductManuals = "PortalProductManuals";
        public const string PortalAccountIsSupplier = "PortalAccountIsSupplier";
        public const string PortalAccountIsPartner = "PortalAccountIsPartner";

        public const string NopId = "NopId";
        
        public const string LocalCmsUser = "LocalCmsUser";
    }
}
