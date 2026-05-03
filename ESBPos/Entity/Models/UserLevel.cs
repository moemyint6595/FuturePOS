using System;
using System.Collections.Generic;
using System.Text;

namespace Entity.Models
{
    public class UserLevel : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public UserPermissions Permissions { get; set; } = new UserPermissions();
    }

    public class UserPermissions
    {
        public bool CanManageUsers { get; set; }
        public bool CanManageItems { get; set; }
        public bool CanManageSales { get; set; }
        public bool CanViewReports { get; set; }
        public bool CanApplyDiscounts { get; set; }
        public bool CanVoidSales { get; set; }
        public bool CanAccessSettings { get; set; }
        public bool CanManageInventory { get; set; }
    }
}
