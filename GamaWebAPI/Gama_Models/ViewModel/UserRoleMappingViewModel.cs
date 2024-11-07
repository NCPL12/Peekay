using System;
using System.Collections.Generic;
using System.Text;

namespace Gama_Model.ViewModel
{
    public class UserRoleMappingViewModel
    {
        public Guid UserRoleId { get; set; }
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }

        public RoleViewModel Role { get; set; }
        public UserViewModel User { get; set; }
    }
}
