using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities
{
    [Table("Applications", Schema = "dbo")]
    public class Application
    {
        [Key]
        public Guid ApplicationId { get; set; }

        [Required]
        [StringLength(235)]
        public string ApplicationName { get; set; }

        [StringLength(256)]
        public string Description { get; set; }

        public virtual ICollection<User> Users { get; set; }

        public virtual ICollection<MembershipEntity> Memberships { get; set; }

    }
}
