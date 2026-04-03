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
    public class DishManagementController : ControllerBase
    {
        private readonly DishManagementBusiness _dishBusiness;

        public DishManagementController(DishManagementBusiness dishBusiness)
        {
            _dishBusiness = dishBusiness;
        }

        [HttpGet("all-dishes")]
        public async Task<IActionResult> GetAllDishes()
        {
            var dishes = await _dishBusiness.GetAllDishes();
            return Ok(new ReturnResult { Result = dishes });
        }

        [HttpPost("dish-paging")]
        public async Task<IActionResult> GetDishesPaging([FromBody] PageDTO page)
        {
            var result = await _dishBusiness.GetDishesPaging(page);
            return Ok(new ReturnResult { Result = result });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDishById(Guid id)
        {
            var dish = await _dishBusiness.GetDishById(id);
            return Ok(new ReturnResult { Result = dish });
        }

        [HttpPost("save-dish")]
        public async Task<IActionResult> SaveDish([FromBody] Dish model)
        {
            var result = await _dishBusiness.SaveDish(model);
            if (result.Result != null) return Ok(new ReturnResult { Result = result.Result });
            return BadRequest(result.Message);
        }

        [HttpPost("delete-dishes")]
        public async Task<IActionResult> DeleteDishes([FromBody] List<Guid> ids)
        {
            var success = await _dishBusiness.DeleteDishes(ids);
            return Ok(new ReturnResult { Result = success });
        }
    }
}
