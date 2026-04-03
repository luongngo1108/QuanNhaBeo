using Backend.Data;
using Backend.Models.Entities;
using Backend.Models.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Business
{
    public class RoleManagementBusiness
    {
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<Role> _roleManager;

        public RoleManagementBusiness(ApplicationDbContext context, RoleManager<Role> roleManager)
        {
            _context = context;
            _roleManager = roleManager;
        }

        public async Task<List<Role>> GetRoles()
        {
            return await _context.Roles
                .OrderBy(r => r.Priority)
                .ToListAsync();
        }

        public async Task<ReturnResult<Role>> SaveRole(Role model)
        {
            var result = new ReturnResult<Role>();

            if (model.Id == Guid.Empty) // Add
            {
                var existing = await _context.Roles.FirstOrDefaultAsync(r => r.Name == model.Name);
                if (existing != null)
                {
                    result.Message = "Role name already exists";
                    return result;
                }

                model.Id = Guid.NewGuid();
                model.Name = model.RoleName;
                model.NormalizedName = model.RoleName?.ToUpper();

                var createResult = await _roleManager.CreateAsync(model);
                if (createResult.Succeeded)
                    result.Result = model;
                else
                    result.Message = string.Join(", ", createResult.Errors.Select(e => e.Description));
            }
            else // Edit
            {
                var role = await _context.Roles.FindAsync(model.Id);
                if (role == null)
                {
                    result.Message = "Role not found";
                    return result;
                }

                role.RoleName = model.RoleName;
                role.RoleDescription = model.RoleDescription;
                role.DisplayName = model.DisplayName;
                role.DefaultScreen = model.DefaultScreen;
                role.Priority = model.Priority;
                role.IsShow = model.IsShow;
                role.Name = model.RoleName;
                role.NormalizedName = model.RoleName?.ToUpper();

                var updateResult = await _roleManager.UpdateAsync(role);
                if (updateResult.Succeeded)
                    result.Result = role;
                else
                    result.Message = string.Join(", ", updateResult.Errors.Select(e => e.Description));
            }

            return result;
        }

        public async Task<bool> DeleteRoles(List<Guid> ids)
        {
            foreach (var id in ids)
            {
                var role = await _context.Roles.FindAsync(id);
                if (role != null)
                {
                    role.DeletedAt = DateTime.UtcNow;
                    await _roleManager.UpdateAsync(role);
                }
            }
            return true;
        }
    }
}
