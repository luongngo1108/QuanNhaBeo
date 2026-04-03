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
    public class EmployeeManagementController : ControllerBase
    {
        private readonly EmployeeManagementBusiness _employeeBusiness;

        public EmployeeManagementController(EmployeeManagementBusiness employeeBusiness)
        {
            _employeeBusiness = employeeBusiness;
        }

        [HttpGet("all-employees")]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _employeeBusiness.GetAllEmployees();
            return Ok(new ReturnResult { Result = employees });
        }

        [HttpPost("employee-paging")]
        public async Task<IActionResult> GetEmployeePaging([FromBody] PageDTO page)
        {
            var roleIds = new List<Guid>(); 
            var result = await _employeeBusiness.GetEmployeesPaging(page, roleIds);
            return Ok(new ReturnResult { Result = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(Guid id)
        {
            var employee = await _employeeBusiness.GetEmployeeById(id);
            return Ok(new ReturnResult { Result = employee });
        }

        [HttpPost("save-employee")]
        public async Task<IActionResult> SaveEmployee([FromBody] SaveEmployeeDTO model)
        {
            var employee = new Employee
            {
                Id = model.EmployeeId,
                Email = model.Email,
                FirstName = model.FirstName,
                MiddleName = model.MiddleName,
                LastName = model.LastName,
                Birth = model.Birth,
                Gender = model.Gender,
                Nationality = model.Nationality,
                AvatarUrl = model.AvatarUrl,
                PhoneNumber = model.PhoneNumber,
                JobTitle = model.JobTitle,
                DateStartContract = model.DateStartContract,
                OwnerId = model.OwnerId,
                Password = model.Password
            };

            var result = await _employeeBusiness.SaveEmployee(employee, model.RoleId);
            if (result.Result != null) return Ok(result);
            return BadRequest(result.Message);
        }

        [HttpPost("delete-employee")]
        public async Task<IActionResult> DeleteEmployee([FromBody] List<Guid> ids)
        {
            var success = await _employeeBusiness.DeleteEmployee(ids);
            return Ok(new ReturnResult { Result = success });
        }
    }

    public class SaveEmployeeDTO
    {
        public Guid EmployeeId { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public DateTime? Birth { get; set; }
        public string Gender { get; set; }
        public string Nationality { get; set; }
        public string AvatarUrl { get; set; }
        public string PhoneNumber { get; set; }
        public string JobTitle { get; set; }
        public DateTime? DateStartContract { get; set; }
        public Guid? OwnerId { get; set; }
        public string Password { get; set; }
        public List<Guid> RoleId { get; set; }
    }
}
