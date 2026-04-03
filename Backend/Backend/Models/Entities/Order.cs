using System;
using System.Collections.Generic;

namespace Backend.Models.Entities
{
    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid TableId { get; set; }
        public Guid EmployeeId { get; set; }
        public string Status { get; set; } = "Pending"; // Pending / Paid / Cancelled
        public decimal TotalAmount { get; set; }
        public string Note { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DeletedAt { get; set; }

        // Navigation (no DB FK constraint — application level only)
        public virtual DiningTable Table { get; set; }
        public virtual Employee Employee { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
