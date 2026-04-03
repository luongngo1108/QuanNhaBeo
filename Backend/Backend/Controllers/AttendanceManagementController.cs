using Backend.Business;
using Backend.Models.DTOs;
using Backend.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceManagementController : ControllerBase
    {
        private readonly AttendanceManagementBusiness _attendanceBusiness;

        public AttendanceManagementController(AttendanceManagementBusiness attendanceBusiness)
        {
            _attendanceBusiness = attendanceBusiness;
        }

        [HttpGet("all-attendance")]
        public async Task<IActionResult> GetAllAttendance()
        {
            var results = await _attendanceBusiness.GetAllAttendance();
            return Ok(new ReturnResult { Result = results });
        }

        [HttpPost("save-attendance")]
        public async Task<IActionResult> SaveAttendance([FromBody] Attendance model)
        {
            var result = await _attendanceBusiness.SaveAttendance(model);
            if (result.Result != null) return Ok(result);
            return BadRequest(result.Message);
        }

        [HttpPost("get-attendance-by-employee-id/{id}")]
        public async Task<IActionResult> GetAttendanceByEmployeeId(Guid id, [FromBody] DateRangeDTO dateRange)
        {
            var start = dateRange?.Start ?? DateTime.MinValue;
            var end = dateRange?.End ?? DateTime.MaxValue;
            var results = await _attendanceBusiness.GetAttendanceByEmployeeId(id, start, end);
            return Ok(new ReturnResult { Result = results });
        }

        [HttpPost("punch-in-out/{id}/{isPunchIn}")]
        public async Task<IActionResult> PunchInOut(Guid id, bool isPunchIn, [FromBody] PunchInOutDTO model)
        {
            // In a real app, handle file upload for imageUrl here
            var success = await _attendanceBusiness.PunchInOut(id, isPunchIn, model.PunchTime, model.Note, model.ImageUrl);
            return Ok(new ReturnResult { Result = success });
        }
    }

    public class DateRangeDTO
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }

    public class PunchInOutDTO
    {
        public string Note { get; set; }
        public DateTime PunchTime { get; set; }
        public string ImageUrl { get; set; }
    }
}
