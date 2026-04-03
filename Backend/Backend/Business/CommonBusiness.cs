using Backend.Data;
using Backend.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Business
{
    public class CommonBusiness
    {
        private readonly ApplicationDbContext _context;

        public CommonBusiness(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Role>> GetAllRoles()
        {
            return await _context.Roles.ToListAsync();
        }

        public async Task<List<DataState>> GetDataStates(string type)
        {
            return await _context.DataStates.Where(x => x.Type == type).ToListAsync();
        }

        public async Task<List<Setting>> GetSettingsByGroup(string group)
        {
            return await _context.Settings.Where(x => x.Group == group).ToListAsync();
        }

        public async Task<bool> SendNotification(Notification notification)
        {
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
