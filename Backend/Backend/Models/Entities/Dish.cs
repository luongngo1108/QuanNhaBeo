using System;
using System.Collections.Generic;

namespace Backend.Models.Entities
{
    public class Dish
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string DishName { get; set; }
        public string DishCode { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string Category { get; set; }
        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DeletedAt { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
