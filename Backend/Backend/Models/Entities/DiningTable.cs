using System;
using System.Collections.Generic;

namespace Backend.Models.Entities
{
    public class DiningTable
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string TableName { get; set; }
        public string TableCode { get; set; }
        public int Capacity { get; set; }
        public string Status { get; set; } = "Available"; // Available / Occupied / Reserved
        public Guid BranchId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DeletedAt { get; set; }

        // Navigation (no DB FK constraint — application level only)
        public virtual Branch Branch { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
    }
}
