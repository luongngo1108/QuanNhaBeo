using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models.Entities
{
    public class Notification : BaseEntity
    {
        [Key]
        public int NotificationId { get; set; }
        public Guid UserId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Type { get; set; }
        public bool? IsRead { get; set; }
        public string ActionUrl { get; set; }

        [ForeignKey("UserId")]
        public virtual Employee Employee { get; set; }
    }

    public class WorkCalendar : BaseEntity
    {
        [Key]
        public int WorkCalendarId { get; set; }
        public Guid UserId { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
        public string Note { get; set; }

        [ForeignKey("UserId")]
        public virtual Employee Employee { get; set; }
        public virtual ICollection<WorkCalendarDetail> Details { get; set; }
    }

    public class WorkCalendarDetail : BaseEntity
    {
        [Key]
        public int WorkCalendarDetailId { get; set; }
        public int WorkCalendarId { get; set; }
        public DateTime? WorkDate { get; set; }
        public double? WorkTime { get; set; }
        public string Shift { get; set; }
        public string Note { get; set; }

        [ForeignKey("WorkCalendarId")]
        public virtual WorkCalendar WorkCalendar { get; set; }
    }
}
