using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models.Entities
{
    public class Attendance : BaseEntity
    {
        [Key]
        public int AttendanceId { get; set; }
        public Guid UserId { get; set; }
        public DateTime? PunchinDate { get; set; }
        public double? PunchinTime { get; set; }
        public string PunchinNote { get; set; }
        public int? PunchinOffset { get; set; }
        public DateTime? PunchoutDate { get; set; }
        public double? PunchoutTime { get; set; }
        public string PunchoutNote { get; set; }
        public int? PunchoutOffset { get; set; }
        public string PunchInImageUrl { get; set; }
        public string PunchOutImageUrl { get; set; }

        [ForeignKey("UserId")]
        public virtual Employee Employee { get; set; }
    }

    public class AttendanceReport : BaseEntity
    {
        [Key]
        public int AttendanceReportId { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public double? TotalLeave { get; set; }
        public double? TotalWork { get; set; }
        public double? TotalOt { get; set; }
        public double? TotalLate { get; set; }
        public double? TotalEarly { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
        public string Note { get; set; }
    }
}
