using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities
{
    [Table("Users", Schema = "dbo")]
    public class User
    {
        [Key]
        public Guid UserId { get; set; }

        [ForeignKey("Application")]
        public Guid ApplicationId { get; set; }

        [Required]
        [StringLength(50)]
        public string UserName { get; set; }

        public bool IsAnonymous { get; set; }

        public DateTime LastActivityDate { get; set; }

        public virtual Application Application { get; set; }

        public virtual MembershipEntity Membership { get; set; }

        public virtual Profiles Profiles { get; set; }

        public virtual IList<Roles> Roles { get; set; }
    }
}
