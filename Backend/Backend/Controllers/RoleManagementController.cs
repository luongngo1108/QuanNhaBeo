using Backend.Business;
using Backend.Models.Entities;
using Backend.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleManagementController : ControllerBase
    {
        private readonly RoleManagementBusiness _roleBusiness;

        public RoleManagementController(RoleManagementBusiness roleBusiness)
        {
            _roleBusiness = roleBusiness;
        }

        [HttpGet("GetRoles")]
        public async Task<IActionResult> GetRoles()
        {
            var roles = await _roleBusiness.GetRoles();
            return Ok(new ReturnResult { Result = roles });
        }

        [HttpPost("SaveRole")]
        public async Task<IActionResult> SaveRole([FromBody] Role model)
        {
            var result = await _roleBusiness.SaveRole(model);
            if (result.Result != null) return Ok(new ReturnResult { Result = result.Result });
            return BadRequest(result.Message);
        }

        [HttpPost("DeleteRoles")]
        public async Task<IActionResult> DeleteRoles([FromBody] List<Guid> ids)
        {
            var success = await _roleBusiness.DeleteRoles(ids);
            return Ok(new ReturnResult { Result = success });
        }
    }
}
