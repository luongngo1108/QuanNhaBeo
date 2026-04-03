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
    public class DishManagementBusiness
    {
        private readonly ApplicationDbContext _context;

        public DishManagementBusiness(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Dish>> GetAllDishes()
        {
            return await _context.Dishs
                .OrderBy(d => d.Category)
                .ThenBy(d => d.DishName)
                .ToListAsync();
        }

        public async Task<PagedDataDTO<Dish>> GetDishesPaging(PageDTO page)
        {
            var query = _context.Dishs.AsQueryable();

            foreach (var filter in page.Filter)
            {
                if (filter.Prop == "dishName" && filter.Value != null)
                    query = query.Where(d => d.DishName.Contains(filter.Value.ToString()));
                if (filter.Prop == "category" && filter.Value != null)
                    query = query.Where(d => d.Category == filter.Value.ToString());
            }

            var totalElements = await query.CountAsync();
            var data = await query
                .OrderBy(d => d.Category).ThenBy(d => d.DishName)
                .Skip(page.PageNumber * page.Size)
                .Take(page.Size)
                .ToListAsync();

            page.TotalElements = totalElements;
            page.TotalPages = (int)Math.Ceiling((double)totalElements / page.Size);

            return new PagedDataDTO<Dish> { Data = data, Page = page };
        }

        public async Task<Dish> GetDishById(Guid id)
        {
            return await _context.Dishs.FindAsync(id);
        }

        public async Task<ReturnResult<Dish>> SaveDish(Dish model)
        {
            var result = new ReturnResult<Dish>();

            if (model.Id == Guid.Empty) // Add
            {
                model.Id = Guid.NewGuid();
                _context.Dishs.Add(model);
                await _context.SaveChangesAsync();
                result.Result = model;
            }
            else // Edit
            {
                var dish = await _context.Dishs.FindAsync(model.Id);
                if (dish == null) { result.Message = "Dish not found"; return result; }

                dish.DishName = model.DishName;
                dish.DishCode = model.DishCode;
                dish.Price = model.Price;
                dish.Description = model.Description;
                dish.ImageUrl = model.ImageUrl;
                dish.Category = model.Category;
                dish.IsAvailable = model.IsAvailable;

                await _context.SaveChangesAsync();
                result.Result = dish;
            }

            return result;
        }

        public async Task<bool> DeleteDishes(List<Guid> ids)
        {
            foreach (var id in ids)
            {
                var dish = await _context.Dishs.FindAsync(id);
                if (dish != null) dish.DeletedAt = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
