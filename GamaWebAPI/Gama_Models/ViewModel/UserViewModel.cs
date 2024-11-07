using System;
using System.Collections.Generic;
using System.Text;

namespace Gama_Model.ViewModel
{
    public class UserViewModel
    {
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string FriendlyName { get; set; }
        public int? FoundryId { get; set; }
        public int? CustomerId { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public string Password { get; set; }

        public ICollection<UserRoleMappingViewModel> UserRoleMappings { get; set; }
        public Guid RoleId { get; set; }

        public string FoundryName { get; set; }
        public string RoleName { get; set; }
        public string CustomerName { get; set; }
        public bool IsUserAuthenticated { get; set; }
        public string OldPassword { get; set; }
    }
}
