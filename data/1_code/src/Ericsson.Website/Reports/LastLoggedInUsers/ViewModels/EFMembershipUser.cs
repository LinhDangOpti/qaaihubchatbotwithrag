using System;

namespace Ericsson.Website.Reports.LastLoggedInUsers.ViewModels
{
    public class EFMembershipUser
    {
        public string UserName { get; set; }

        public Guid UserId { get; set; }

        public string Email { get; set; }

        public string PasswordQuestion { get; set; }

        public string Comment { get; set; }

        public bool IsApproved { get; set; }

        public bool IsLockedOut { get; set; }

        public DateTime CreateDate { get; set; }

        public DateTime LastLoginDate { get; set; }

        public DateTime LastActivityDate { get; set; }

        public DateTime LastPasswordChangedDate { get; set; }

        public DateTime LastLockoutDate { get; set; }
    }
}