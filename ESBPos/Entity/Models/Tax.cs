using System;
using System.Collections.Generic;
using System.Text;

namespace Entity.Models
{
    public class Tax : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal Rate { get; set; } // e.g., 10 for 10%
        public bool IsActive { get; set; } = true;
    }
}
