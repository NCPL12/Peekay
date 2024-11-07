using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class UserRoleMapping
    {
        public Guid UserRoleId { get; set; }
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }

        public virtual Role Role { get; set; }
        public virtual User User { get; set; }
    }
}
