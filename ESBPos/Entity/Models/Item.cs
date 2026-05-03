using System;
using System.Collections.Generic;
using System.Text;

namespace Entity.Models
{
    public class Item : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public Guid SubCategoryId { get; set; }
        public Guid TaxId { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public int StockQuantity { get; set; }
        public int LowStockThreshold { get; set; } = 5;
        public bool IsAvailable { get; set; } = true;
        public bool TrackInventory { get; set; } = true;
        public string ImagePath { get; set; } = string.Empty;
    }
}
