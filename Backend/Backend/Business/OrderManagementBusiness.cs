using Backend.Data;
using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Backend.Models.DTOs;

namespace Backend.Business
{
    public class OrderManagementBusiness
    {
        private readonly ApplicationDbContext _context;

        public OrderManagementBusiness(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Order>> GetAllOrders()
        {
            return await _context.Orders
                .Include(o => o.Table)
                .Include(o => o.Employee)
                .Include(o => o.OrderDetails).ThenInclude(od => od.Dish)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<Order> GetOrderById(Guid id)
        {
            return await _context.Orders
                .Include(o => o.Table).ThenInclude(t => t.Branch)
                .Include(o => o.Employee)
                .Include(o => o.OrderDetails).ThenInclude(od => od.Dish)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<Order>> GetOrdersByTable(Guid tableId)
        {
            return await _context.Orders
                .Include(o => o.OrderDetails).ThenInclude(od => od.Dish)
                .Where(o => o.TableId == tableId && o.Status == "Pending")
                .ToListAsync();
        }

        public async Task<ReturnResult<Order>> CreateOrder(CreateOrderDTO dto)
        {
            var result = new ReturnResult<Order>();

            if (dto.OrderDetails == null || !dto.OrderDetails.Any())
            {
                result.Message = "Order must have at least one item";
                return result;
            }

            var order = new Order
            {
                Id = Guid.NewGuid(),
                TableId = dto.TableId,
                EmployeeId = dto.EmployeeId,
                Note = dto.Note,
                Status = "Pending",
                TotalAmount = 0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            decimal total = 0;
            foreach (var item in dto.OrderDetails)
            {
                var dish = await _context.Dishs.FindAsync(item.DishId);
                if (dish == null) continue;

                var subTotal = dish.Price * item.Quantity;
                total += subTotal;

                var detail = new OrderDetail
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    DishId = item.DishId,
                    Quantity = item.Quantity,
                    UnitPrice = dish.Price,
                    SubTotal = subTotal,
                    Note = item.Note,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.OrdersDetails.Add(detail);
            }

            order.TotalAmount = total;

            // Update table status to Occupied
            var table = await _context.Tables.FindAsync(order.TableId);
            if (table != null) table.Status = "Occupied";

            await _context.SaveChangesAsync();

            result.Result = await GetOrderById(order.Id);
            return result;
        }

        public async Task<ReturnResult<Order>> PayOrder(Guid orderId)
        {
            var result = new ReturnResult<Order>();

            var order = await _context.Orders
                .Include(o => o.Table)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) { result.Message = "Order not found"; return result; }
            if (order.Status != "Pending") { result.Message = "Order is not in Pending status"; return result; }

            order.Status = "Paid";
            order.UpdatedAt = DateTime.UtcNow;

            // Check if table still has pending orders, if not set Available
            var pendingOrders = await _context.Orders
                .Where(o => o.TableId == order.TableId && o.Status == "Pending" && o.Id != orderId)
                .AnyAsync();

            if (!pendingOrders && order.Table != null)
                order.Table.Status = "Available";

            await _context.SaveChangesAsync();
            result.Result = order;
            return result;
        }

        public async Task<ReturnResult<Order>> CancelOrder(Guid orderId)
        {
            var result = new ReturnResult<Order>();

            var order = await _context.Orders
                .Include(o => o.Table)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) { result.Message = "Order not found"; return result; }

            order.Status = "Cancelled";
            order.UpdatedAt = DateTime.UtcNow;

            var pendingOrders = await _context.Orders
                .Where(o => o.TableId == order.TableId && o.Status == "Pending" && o.Id != orderId)
                .AnyAsync();

            if (!pendingOrders && order.Table != null)
                order.Table.Status = "Available";

            await _context.SaveChangesAsync();
            result.Result = order;
            return result;
        }

        public async Task<bool> DeleteOrders(List<Guid> ids)
        {
            foreach (var id in ids)
            {
                var order = await _context.Orders.FindAsync(id);
                if (order != null) order.DeletedAt = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();
            return true;
        }
    }

    public class CreateOrderDTO
    {
        public Guid TableId { get; set; }
        public Guid EmployeeId { get; set; }
        public string Note { get; set; }
        public List<OrderDetailItemDTO> OrderDetails { get; set; }
    }

    public class OrderDetailItemDTO
    {
        public Guid DishId { get; set; }
        public int Quantity { get; set; }
        public string Note { get; set; }
    }
}
