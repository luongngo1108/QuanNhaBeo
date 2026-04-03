using Backend.Business;
using Backend.Models.Entities;
using Backend.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Controllers
{
    [Authorize]
    [ApiController]

    [Route("api/[controller]")]
    public class BranchManagementController : ControllerBase
    {
        private readonly BranchManagementBusiness _branchBusiness;

        public BranchManagementController(BranchManagementBusiness branchBusiness)
        {
            _branchBusiness = branchBusiness;
        }

        [HttpGet("all-branches")]
        public async Task<IActionResult> GetAllBranches()
        {
            var branches = await _branchBusiness.GetAllBranches();
            return Ok(new ReturnResult { Result = branches });
        }

        [HttpPost("branch-paging")]
        public async Task<IActionResult> GetBranchesPaging([FromBody] PageDTO page)
        {
            var result = await _branchBusiness.GetBranchesPaging(page);
            return Ok(new ReturnResult { Result = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBranchById(Guid id)
        {
            var branch = await _branchBusiness.GetBranchById(id);
            return Ok(new ReturnResult { Result = branch });
        }

        [HttpPost("save-branch")]
        public async Task<IActionResult> SaveBranch([FromBody] Branch model)
        {
            var result = await _branchBusiness.SaveBranch(model);
            if (result.Result != null) return Ok(new ReturnResult { Result = result.Result });
            return BadRequest(result.Message);
        }

        [HttpPost("delete-branches")]
        public async Task<IActionResult> DeleteBranches([FromBody] List<Guid> ids)
        {
            var success = await _branchBusiness.DeleteBranches(ids);
            return Ok(new ReturnResult { Result = success });
        }
    }
}
