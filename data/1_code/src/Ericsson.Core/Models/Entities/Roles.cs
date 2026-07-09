using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities
{
    [Table("Roles", Schema = "dbo")]
    public class Roles
    {

        [Key]
        public Guid RoleId { get; set; }


        public virtual IList<User> Users { get; set; }

    }
}
