using Backend.Business;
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
    public class OrderManagementController : ControllerBase
    {
        private readonly OrderManagementBusiness _orderBusiness;

        public OrderManagementController(OrderManagementBusiness orderBusiness)
        {
            _orderBusiness = orderBusiness;
        }

        [HttpGet("all-orders")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderBusiness.GetAllOrders();
            return Ok(new ReturnResult { Result = orders });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(Guid id)
        {
            var order = await _orderBusiness.GetOrderById(id);
            return Ok(new ReturnResult { Result = order });
        }

        [HttpGet("by-table/{tableId}")]
        public async Task<IActionResult> GetOrdersByTable(Guid tableId)
        {
            var orders = await _orderBusiness.GetOrdersByTable(tableId);
            return Ok(new ReturnResult { Result = orders });
        }

        [HttpPost("create-order")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDTO model)
        {
            var result = await _orderBusiness.CreateOrder(model);
            if (result.Result != null) return Ok(new ReturnResult { Result = result.Result });
            return BadRequest(result.Message);
        }

        [HttpPost("pay-order/{id}")]
        public async Task<IActionResult> PayOrder(Guid id)
        {
            var result = await _orderBusiness.PayOrder(id);
            if (result.Result != null) return Ok(new ReturnResult { Result = result.Result });
            return BadRequest(result.Message);
        }

        [HttpPost("cancel-order/{id}")]
        public async Task<IActionResult> CancelOrder(Guid id)
        {
            var result = await _orderBusiness.CancelOrder(id);
            if (result.Result != null) return Ok(new ReturnResult { Result = result.Result });
            return BadRequest(result.Message);
        }

        [HttpPost("delete-orders")]
        public async Task<IActionResult> DeleteOrders([FromBody] List<Guid> ids)
        {
            var success = await _orderBusiness.DeleteOrders(ids);
            return Ok(new ReturnResult { Result = success });
        }
    }
}
