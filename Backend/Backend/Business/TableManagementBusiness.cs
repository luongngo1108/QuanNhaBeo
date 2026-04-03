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
    public class TableManagementBusiness
    {
        private readonly ApplicationDbContext _context;

        public TableManagementBusiness(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<DiningTable>> GetAllTables()
        {
            return await _context.Tables
                .Include(t => t.Branch)
                .OrderBy(t => t.TableName)
                .ToListAsync();
        }

        public async Task<PagedDataDTO<DiningTable>> GetTablesPaging(PageDTO page)
        {
            var query = _context.Tables.Include(t => t.Branch).AsQueryable();

            foreach (var filter in page.Filter)
            {
                if (filter.Prop == "tableName" && filter.Value != null)
                    query = query.Where(t => t.TableName.Contains(filter.Value.ToString()));
            }

            var totalElements = await query.CountAsync();
            var data = await query
                .OrderBy(t => t.TableName)
                .Skip(page.PageNumber * page.Size)
                .Take(page.Size)
                .ToListAsync();

            page.TotalElements = totalElements;
            page.TotalPages = (int)Math.Ceiling((double)totalElements / page.Size);

            return new PagedDataDTO<DiningTable> { Data = data, Page = page };
        }

        public async Task<DiningTable> GetTableById(Guid id)
        {
            return await _context.Tables
                .Include(t => t.Branch)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<ReturnResult<DiningTable>> SaveTable(DiningTable model)
        {
            var result = new ReturnResult<DiningTable>();

            if (model.Id == Guid.Empty) // Add
            {
                model.Id = Guid.NewGuid();
                _context.Tables.Add(model);
                await _context.SaveChangesAsync();
                result.Result = model;
            }
            else // Edit
            {
                var table = await _context.Tables.FindAsync(model.Id);
                if (table == null) { result.Message = "Table not found"; return result; }

                table.TableName = model.TableName;
                table.TableCode = model.TableCode;
                table.Capacity = model.Capacity;
                table.Status = model.Status;
                table.BranchId = model.BranchId;

                await _context.SaveChangesAsync();
                result.Result = table;
            }

            return result;
        }

        public async Task<bool> UpdateTableStatus(Guid id, string status)
        {
            var table = await _context.Tables.FindAsync(id);
            if (table == null) return false;
            table.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTables(List<Guid> ids)
        {
            foreach (var id in ids)
            {
                var table = await _context.Tables.FindAsync(id);
                if (table != null) table.DeletedAt = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
