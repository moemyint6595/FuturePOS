using System;
using System.Collections.Generic;
using System.Text;

namespace Entity.Models
{
    public class Discount : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public DiscountType Type { get; set; }
        public decimal Value { get; set; } // Percentage or fixed amount
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public enum DiscountType
    {   
        Percentage,
        FixedAmount
    }
}
