using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities
{
    [Table("UsersInRoles", Schema = "dbo")]
    public class UsersInRoles
    {

        public Guid RoleId { get; set; }

        public Guid UserId { get; set; }

    }
}
