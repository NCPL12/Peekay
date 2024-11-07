using System;
using System.Collections.Generic;
using System.Text;

namespace Gama_Model.ViewModel
{
    public class RoleViewModel
    {
        public Guid RoleId { get; set; }
        public string RoleName { get; set; }

        public ICollection<UserRoleMappingViewModel> UserRoleMappings { get; set; }
    }
}
