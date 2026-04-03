using Backend.Data;
using Backend.Models.DTOs;
using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Business
{
    public class AttendanceManagementBusiness
    {
        private readonly ApplicationDbContext _context;

        public AttendanceManagementBusiness(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Attendance>> GetAllAttendance()
        {
            return await _context.Attendances
                .Include(a => a.Employee)
                .OrderByDescending(a => a.PunchinDate)
                .ToListAsync();
        }

        public async Task<ReturnResult<Attendance>> SaveAttendance(Attendance model)
        {
            var result = new ReturnResult<Attendance>();

            if (model.AttendanceId == 0) // Add new
            {
                var attendance = new Attendance
                {
                    UserId = model.UserId,
                    PunchinDate = model.PunchinDate,
                    PunchinTime = model.PunchinDate?.Ticks, // Simplified
                    PunchinNote = model.PunchinNote,
                    PunchinOffset = model.PunchinOffset,
                    PunchoutDate = model.PunchoutDate,
                    PunchoutTime = model.PunchoutDate?.Ticks,
                    PunchoutNote = model.PunchoutNote,
                    PunchoutOffset = model.PunchoutOffset
                };

                _context.Attendances.Add(attendance);
                await _context.SaveChangesAsync();
                result.Result = attendance;
            }
            else // Edit
            {
                var attendance = await _context.Attendances.FindAsync(model.AttendanceId);
                if (attendance == null)
                {
                    result.Message = "Attendance not found";
                    return result;
                }

                attendance.PunchinDate = model.PunchinDate ?? attendance.PunchinDate;
                attendance.PunchinNote = model.PunchinNote ?? attendance.PunchinNote;
                attendance.PunchoutDate = model.PunchoutDate ?? attendance.PunchoutDate;
                attendance.PunchoutNote = model.PunchoutNote ?? attendance.PunchoutNote;
                // update other fields...

                await _context.SaveChangesAsync();
                result.Result = attendance;
            }

            return result;
        }

        public async Task<List<Attendance>> GetAttendanceByEmployeeId(Guid employeeId, DateTime start, DateTime end)
        {
            return await _context.Attendances
                .Where(a => a.UserId == employeeId && a.PunchinDate >= start && a.PunchinDate <= end)
                .OrderByDescending(a => a.PunchinDate)
                .ToListAsync();
        }

        public async Task<bool> PunchInOut(Guid employeeId, bool isPunchIn, DateTime punchTime, string note, string imageUrl)
        {
            if (isPunchIn)
            {
                var attendance = new Attendance
                {
                    UserId = employeeId,
                    PunchinDate = punchTime,
                    PunchinTime = punchTime.Ticks,
                    PunchinNote = note,
                    PunchInImageUrl = imageUrl
                };
                _context.Attendances.Add(attendance);
            }
            else
            {
                var attendance = await _context.Attendances
                    .Where(a => a.UserId == employeeId && a.PunchoutDate == null)
                    .OrderByDescending(a => a.PunchinDate)
                    .FirstOrDefaultAsync();

                if (attendance != null)
                {
                    attendance.PunchoutDate = punchTime;
                    attendance.PunchoutTime = punchTime.Ticks;
                    attendance.PunchoutNote = note;
                    attendance.PunchOutImageUrl = imageUrl;
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
