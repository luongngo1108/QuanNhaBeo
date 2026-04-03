using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models.Entities
{
    public class DataState : BaseEntity
    {
        [Key]
        public int DataStateId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public string Color { get; set; }
        public bool? IsStatic { get; set; }
    }

    public class LeaveType : BaseEntity
    {
        [Key]
        public int LeaveTypeId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public bool? IsActive { get; set; }
    }

    public class LeaveEntitlement : BaseEntity
    {
        [Key]
        public int LeaveEntitlementId { get; set; }
        public Guid UserId { get; set; }
        public int LeaveTypeId { get; set; }
        public double? Entitlement { get; set; }
        public double? Balance { get; set; }
        public int? Year { get; set; }

        [ForeignKey("UserId")]
        public virtual Employee Employee { get; set; }
        [ForeignKey("LeaveTypeId")]
        public virtual LeaveType LeaveType { get; set; }
    }

    public class LeaveRequest : BaseEntity
    {
        [Key]
        public int LeaveRequestId { get; set; }
        public Guid UserId { get; set; }
        public int? LeaveEntitlementId { get; set; }
        public DateTime? LeaveDateFrom { get; set; }
        public DateTime? LeaveDateTo { get; set; }
        public string Session { get; set; }
        public double? NumberOfHour { get; set; }
        public int? Status { get; set; }
        public string Note { get; set; }
        public string Reason { get; set; }
        public string ReasonRejected { get; set; }

        [ForeignKey("UserId")]
        public virtual Employee Employee { get; set; }
        [ForeignKey("LeaveEntitlementId")]
        public virtual LeaveEntitlement LeaveEntitlement { get; set; }
        [ForeignKey("Status")]
        public virtual DataState DataStateStatus { get; set; }
    }
}
