using System;
using System.Collections.Generic;

#nullable disable

namespace Gama_WebAPI.Models
{
    public partial class User
    {
        public User()
        {
            UserRoleMappings = new HashSet<UserRoleMapping>();
        }

        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string FriendlyName { get; set; }
        public string Password { get; set; }
        public int? FoundryId { get; set; }
        public int? CustomerId { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? LastLoginDate { get; set; }

        public virtual ICollection<UserRoleMapping> UserRoleMappings { get; set; }
    }
}
