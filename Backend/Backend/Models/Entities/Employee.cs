using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace Backend.Models.Entities
{
    public class Employee : IdentityUser<Guid>
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        // Email and PhoneNumber are in IdentityUser
        public DateTime? Birth { get; set; }
        public string Gender { get; set; }
        public string Password { get; set; } // Note: IdentityUser already has PasswordHash
        public string Nationality { get; set; }
        public string AvatarUrl { get; set; }
        public string JobTitle { get; set; }
        public DateTime? DateStartContract { get; set; }
        public Guid? OwnerId { get; set; }
        public bool? IsAppliedFace { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DeletedAt { get; set; }

        public virtual Employee Manager { get; set; }
        public virtual ICollection<WorkCalendar> WorkCalendars { get; set; }
        public virtual ICollection<Attendance> Attendances { get; set; }
        public virtual ICollection<AttendanceReport> AttendanceReports { get; set; }
        public virtual ICollection<EmployeeRole> UserRoles { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
    }
}
