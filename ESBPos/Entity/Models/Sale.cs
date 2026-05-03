using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entity.Models
{
    public class Sale : BaseEntity
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        public Guid UserId { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public SaleStatus Status { get; set; }
        public string Notes { get; set; } = string.Empty;

        [Ignore] // This tells SQLite to ignore this property (not store in database)
        public List<SaleItem> SaleItems { get; set; } = new(); // Navigation property for UI use onl
    }

    public class SaleItem : BaseEntity
    {
        public Guid SaleId { get; set; }
        public Guid ItemId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal TotalPrice { get; set; }

        [Ignore]
        public Item? Item { get; set; } // Optional: to load item details
    }

    public enum PaymentMethod
    {
        Cash,
        Card,
        MobilePayment,
        Other
    }

    public enum SaleStatus
    {
        Pending,
        Completed,
        Voided,
        Refunded
    }
}
