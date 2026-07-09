namespace Ericsson.Core.Services.Interfaces
{
    public class UserPortalProfile
    {
        /// <summary>
        /// Portal account name.
        /// </summary>
        public string Account { get; set; }
        public int AccountId { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsSelected { get; set; }
        public string LoginId { get; set; }
        public string Logo { get; set; }
        public string RoleType { get; set; }
        public string Signum { get; set; }
        public int UnreadNotificationsNumber { get; set; }
        public string Url { get; set; }
        public string UserName { get; set; }
        public string ProductManuals { get; set; }
        public bool IsSupplier { get; set; }
        public bool IsPartner { get; set; }
    }
}