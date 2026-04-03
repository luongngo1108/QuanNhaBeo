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
    public class TableManagementController : ControllerBase
    {
        private readonly TableManagementBusiness _tableBusiness;

        public TableManagementController(TableManagementBusiness tableBusiness)
        {
            _tableBusiness = tableBusiness;
        }

        [HttpGet("all-tables")]
        public async Task<IActionResult> GetAllTables()
        {
            var tables = await _tableBusiness.GetAllTables();
            return Ok(new ReturnResult { Result = tables });
        }

        [HttpPost("table-paging")]
        public async Task<IActionResult> GetTablesPaging([FromBody] PageDTO page)
        {
            var result = await _tableBusiness.GetTablesPaging(page);
            return Ok(new ReturnResult { Result = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTableById(Guid id)
        {
            var table = await _tableBusiness.GetTableById(id);
            return Ok(new ReturnResult { Result = table });
        }

        [HttpPost("save-table")]
        public async Task<IActionResult> SaveTable([FromBody] DiningTable model)
        {
            var result = await _tableBusiness.SaveTable(model);
            if (result.Result != null) return Ok(new ReturnResult { Result = result.Result });
            return BadRequest(result.Message);
        }

        [HttpPost("update-status/{id}")]
        public async Task<IActionResult> UpdateTableStatus(Guid id, [FromBody] string status)
        {
            var success = await _tableBusiness.UpdateTableStatus(id, status);
            return Ok(new ReturnResult { Result = success });
        }

        [HttpPost("delete-tables")]
        public async Task<IActionResult> DeleteTables([FromBody] List<Guid> ids)
        {
            var success = await _tableBusiness.DeleteTables(ids);
            return Ok(new ReturnResult { Result = success });
        }
    }
}
