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
    public class BranchManagementBusiness
    {
        private readonly ApplicationDbContext _context;

        public BranchManagementBusiness(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Branch>> GetAllBranches()
        {
            return await _context.Branchs
                .OrderBy(b => b.Name)
                .ToListAsync();
        }

        public async Task<PagedDataDTO<Branch>> GetBranchesPaging(PageDTO page)
        {
            var query = _context.Branchs.AsQueryable();

            foreach (var filter in page.Filter)
            {
                if (filter.Prop == "name" && filter.Value != null)
                    query = query.Where(b => b.Name.Contains(filter.Value.ToString()));
            }

            var totalElements = await query.CountAsync();
            var data = await query
                .OrderBy(b => b.Name)
                .Skip(page.PageNumber * page.Size)
                .Take(page.Size)
                .ToListAsync();

            page.TotalElements = totalElements;
            page.TotalPages = (int)Math.Ceiling((double)totalElements / page.Size);

            return new PagedDataDTO<Branch> { Data = data, Page = page };
        }

        public async Task<Branch> GetBranchById(Guid id)
        {
            return await _context.Branchs.FindAsync(id);
        }

        public async Task<ReturnResult<Branch>> SaveBranch(Branch model)
        {
            var result = new ReturnResult<Branch>();

            if (model.Id == Guid.Empty) // Add
            {
                model.Id = Guid.NewGuid();
                _context.Branchs.Add(model);
                await _context.SaveChangesAsync();
                result.Result = model;
            }
            else // Edit
            {
                var branch = await _context.Branchs.FindAsync(model.Id);
                if (branch == null) { result.Message = "Branch not found"; return result; }

                branch.Name = model.Name;
                branch.Address = model.Address;
                branch.Phone = model.Phone;
                branch.Description = model.Description;
                branch.IsActive = model.IsActive;

                await _context.SaveChangesAsync();
                result.Result = branch;
            }

            return result;
        }

        public async Task<bool> DeleteBranches(List<Guid> ids)
        {
            foreach (var id in ids)
            {
                var branch = await _context.Branchs.FindAsync(id);
                if (branch != null) branch.DeletedAt = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
