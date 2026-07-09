namespace Ericsson.Core
{
    public partial class Global
    {
        public static class CmsRole
        {
            public const string WebAdmins = "WebAdmins";
            public const string CmsAdmins = "CmsAdmins";
            public const string Administrators = "Administrators";
            public const string WebEditors = "WebEditors";
            public const string CmsEditors = "CmsEditors";
            public const string HubWeb = "agency-hub-web";
            
            public const string StoryTellingEditor = "storytelling-template";

            public const string ExternalReviewRole = "ExternalReviewers";

            // used in AuthorizeAttribute
            public const string AuthorizedAdmin = Administrators + "," + WebAdmins + "," + CmsAdmins;
        }

        public static class AuthorizationRoleGroup
        {
            public const string AdminGroup = CmsRole.Administrators + "," + CmsRole.CmsAdmins + "," + CmsRole.WebAdmins;
        }
    }
}