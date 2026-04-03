using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models.Entities
{
    public class EmployeeRole : IdentityUserRole<Guid>
    {
        public virtual Employee Employee { get; set; }
        public virtual Role Role { get; set; }
    }

    public class Permission : BaseEntity
    {
        [Key]
        public int PermissionId { get; set; }
        public string DisplayName { get; set; }
        public string PermissionValue { get; set; } // Renamed from permission in js to avoid collision
        public string Screen { get; set; }
        public string Description { get; set; }
    }

    public class RolePermission : BaseEntity
    {
        public Guid RoleId { get; set; }
        public int PermissionId { get; set; }

        [ForeignKey("RoleId")]
        public virtual Role Role { get; set; }
        [ForeignKey("PermissionId")]
        public virtual Permission Permission { get; set; }
    }

    public class Setting : BaseEntity
    {
        [Key]
        public int SettingId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public string Group { get; set; }
    }

    public class Token : BaseEntity
    {
        [Key]
        public int TokenId { get; set; }
        public string TokenValue { get; set; }
        public Guid UserId { get; set; }
        public string Type { get; set; }
        public DateTime? Expires { get; set; }
        public bool? Blacklisted { get; set; }

        [ForeignKey("UserId")]
        public virtual Employee Employee { get; set; }
    }
}
