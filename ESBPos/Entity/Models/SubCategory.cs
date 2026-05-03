using System;
using System.Collections.Generic;
using System.Text;

namespace Entity.Models
{
    public class SubCategory : BaseEntity
    {
        public Guid CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
    }
}
