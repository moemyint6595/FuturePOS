using System;
using System.Collections.Generic;
using System.Text;

namespace Entity.Models
{
    public class User : BaseEntity
    {
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string UserLevelId { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime LastLogin { get; set; }
    }
}
