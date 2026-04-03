using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace Backend.Models.Entities
{
    public class Role : IdentityRole<Guid>
    {
        public string RoleName { get; set; }
        public string RoleDescription { get; set; }
        public string DisplayName { get; set; }
        public string DefaultScreen { get; set; }
        public int? Priority { get; set; }
        public bool? IsShow { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DeletedAt { get; set; }

        public virtual ICollection<EmployeeRole> UserRoles { get; set; }
        public virtual ICollection<RolePermission> RolePermissions { get; set; }
    }
}
