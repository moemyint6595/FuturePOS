using System;
using System.Collections.Generic;
using System.Text;

namespace Entity.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public string Icon { get; set; } = string.Empty;
    }
}
