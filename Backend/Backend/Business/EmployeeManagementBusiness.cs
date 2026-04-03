using Backend.Data;
using Backend.Models.DTOs;
using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Backend.Business
{
    public class EmployeeManagementBusiness
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Employee> _userManager;

        public EmployeeManagementBusiness(ApplicationDbContext context, UserManager<Employee> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<List<Employee>> GetAllEmployees()
        {
            return await _context.Employees
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .OrderBy(u => u.UserRoles.Select(ur => ur.Role.Priority).Min())
                .ToListAsync();
        }

        public async Task<PagedDataDTO<Employee>> GetEmployeesPaging(PageDTO page, List<Guid> roleIds)
        {
            var maxPriority = await _context.Roles
                .Where(r => roleIds.Contains(r.Id))
                .MinAsync(r => r.Priority);

            var query = _context.Employees
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .Include(u => u.Manager)
                .Where(u => u.UserRoles.Any(ur => ur.Role.Priority >= maxPriority));

            // Filtering logic here (simplified)
            foreach (var filter in page.Filter)
            {
                if (filter.Prop == "employeeName" && filter.Value != null)
                {
                    var search = filter.Value.ToString();
                    query = query.Where(u => (u.FirstName + " " + u.MiddleName + " " + u.LastName).Contains(search));
                }
            }

            var totalElements = await query.CountAsync();
            var data = await query
                .Skip(page.PageNumber * page.Size)
                .Take(page.Size)
                .ToListAsync();

            page.TotalElements = totalElements;
            page.TotalPages = (int)Math.Ceiling((double)totalElements / page.Size);

            return new PagedDataDTO<Employee>
            {
                Data = data,
                Page = page
            };
        }

        public async Task<Employee> GetEmployeeById(Guid id)
        {
            return await _context.Employees
                .Include(u => u.Manager)
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<ReturnResult<Employee>> SaveEmployee(Employee model, List<Guid> roleIds)
        {
            var result = new ReturnResult<Employee>();

            if (model.Id == Guid.Empty) // Add new
            {
                var existing = await _context.Employees.FirstOrDefaultAsync(u => u.Email == model.Email);
                if (existing != null)
                {
                    result.Message = "Email already exists";
                    return result;
                }

                if (string.IsNullOrEmpty(model.Password))
                {
                    model.Password = "123456";
                }

                var user = new Employee
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    MiddleName = model.MiddleName,
                    LastName = model.LastName,
                    Birth = model.Birth,
                    Gender = model.Gender,
                    Nationality = model.Nationality,
                    AvatarUrl = model.AvatarUrl,
                    PhoneNumber = model.PhoneNumber,
                    JobTitle = model.JobTitle,
                    DateStartContract = model.DateStartContract,
                    OwnerId = model.OwnerId
                };

                var createResult = await _userManager.CreateAsync(user, model.Password);
                if (createResult.Succeeded)
                {
                    if (roleIds != null && roleIds.Any())
                    {
                        foreach (var roleId in roleIds)
                        {
                            var role = await _context.Roles.FindAsync(roleId);
                            if (role != null)
                            {
                                await _userManager.AddToRoleAsync(user, role.Name);
                            }
                        }
                    }
                    result.Result = user;
                }
                else
                {
                    result.Message = string.Join(", ", createResult.Errors.Select(e => e.Description));
                }
            }
            else // Edit
            {
                var user = await _context.Employees.FindAsync(model.Id);
                if (user == null)
                {
                    result.Message = "Employee not found";
                    return result;
                }

                user.FirstName = model.FirstName ?? user.FirstName;
                user.MiddleName = model.MiddleName ?? user.MiddleName;
                user.LastName = model.LastName ?? user.LastName;
                user.Gender = model.Gender ?? user.Gender;
                user.Birth = model.Birth ?? user.Birth;
                user.Nationality = model.Nationality ?? user.Nationality;
                user.AvatarUrl = model.AvatarUrl ?? user.AvatarUrl;
                user.PhoneNumber = model.PhoneNumber ?? user.PhoneNumber;
                user.JobTitle = model.JobTitle ?? user.JobTitle;
                user.DateStartContract = model.DateStartContract ?? user.DateStartContract;
                user.OwnerId = model.OwnerId ?? user.OwnerId;

                var updateResult = await _userManager.UpdateAsync(user);
                if (updateResult.Succeeded)
                {
                    if (roleIds != null)
                    {
                        var currentRoles = await _userManager.GetRolesAsync(user);
                        await _userManager.RemoveFromRolesAsync(user, currentRoles);

                        foreach (var roleId in roleIds)
                        {
                            var role = await _context.Roles.FindAsync(roleId);
                            if (role != null)
                            {
                                await _userManager.AddToRoleAsync(user, role.Name);
                            }
                        }
                    }
                    result.Result = user;
                }
                else
                {
                    result.Message = string.Join(", ", updateResult.Errors.Select(e => e.Description));
                }
            }

            return result;
        }

        public async Task<bool> DeleteEmployee(List<Guid> ids)
        {
            foreach (var id in ids)
            {
                var user = await _context.Employees.FindAsync(id);
                if (user != null)
                {
                    user.DeletedAt = DateTime.UtcNow;
                    await _userManager.UpdateAsync(user);
                }
            }
            return true;
        }
    }
}
