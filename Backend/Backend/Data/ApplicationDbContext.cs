using Backend.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Backend.Data
{
    public class ApplicationDbContext : IdentityDbContext<Employee, Role, Guid, IdentityUserClaim<Guid>, EmployeeRole, IdentityUserLogin<Guid>, IdentityRoleClaim<Guid>, IdentityUserToken<Guid>>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<AttendanceReport> AttendanceReports { get; set; }
        public DbSet<DataState> DataStates { get; set; }
        public DbSet<LeaveType> LeaveTypes { get; set; }
        public DbSet<LeaveEntitlement> LeaveEntitlements { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<Setting> Settings { get; set; }
        public DbSet<Token> Tokens { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<WorkCalendar> WorkCalendars { get; set; }
        public DbSet<WorkCalendarDetail> WorkCalendarDetails { get; set; }

        // Restaurant management DbSets
        public DbSet<Branch> Branchs { get; set; }
        public DbSet<DiningTable> Tables { get; set; }
        public DbSet<Dish> Dishs { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrdersDetails { get; set; }

        public DbSet<Employee> Employees => Users;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<EmployeeRole>(userRole =>
            {
                userRole.ToTable("EMPLOYEE_ROLES");
                userRole.HasKey(ur => new { ur.UserId, ur.RoleId });

                userRole.HasOne(ur => ur.Role)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(ur => ur.RoleId)
                    .IsRequired();

                userRole.HasOne(ur => ur.Employee)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(ur => ur.UserId)
                    .IsRequired();
            });

            builder.Entity<Role>(x => x.ToTable("ROLES"));
            builder.Entity<IdentityUserClaim<Guid>>(x => x.ToTable("EMPLOYEE_CLAIMS"));
            builder.Entity<IdentityUserLogin<Guid>>(x => x.ToTable("EMPLOYEE_LOGINS"));
            builder.Entity<IdentityUserToken<Guid>>(x => x.ToTable("EMPLOYEE_TOKENS"));
            builder.Entity<IdentityRoleClaim<Guid>>(x => x.ToTable("ROLE_CLAIMS"));

            builder.Entity<RolePermission>(rp =>
            {
                rp.HasKey(x => new { x.RoleId, x.PermissionId });
            });

            builder.Entity<Employee>(u =>
            {
                u.ToTable("EMPLOYEES");
                u.HasOne(x => x.Manager)
                    .WithMany()
                    .HasForeignKey(x => x.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Restaurant: Branch -> DiningTable (no DB FK constraint)
            builder.Entity<Branch>(b =>
            {
                b.ToTable("BRANCHS");
                b.HasKey(x => x.Id);
                b.HasMany(x => x.Tables)
                    .WithOne(x => x.Branch)
                    .HasForeignKey(x => x.BranchId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<DiningTable>(t =>
            {
                t.ToTable("TABLES");
                t.HasKey(x => x.Id);
                t.HasMany(x => x.Orders)
                    .WithOne(x => x.Table)
                    .HasForeignKey(x => x.TableId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<Dish>(d =>
            {
                d.ToTable("DISHS");
                d.HasKey(x => x.Id);
                d.HasMany(x => x.OrderDetails)
                    .WithOne(x => x.Dish)
                    .HasForeignKey(x => x.DishId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<Order>(o =>
            {
                o.ToTable("ORDERS");
                o.HasKey(x => x.Id);
                o.HasMany(x => x.OrderDetails)
                    .WithOne(x => x.Order)
                    .HasForeignKey(x => x.OrderId)
                    .OnDelete(DeleteBehavior.NoAction);
                o.HasOne(x => x.Employee)
                    .WithMany(e => e.Orders)
                    .HasForeignKey(x => x.EmployeeId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            builder.Entity<OrderDetail>(od =>
            {
                od.ToTable("ORDERS_DETAILS");
                od.HasKey(x => x.Id);
            });

            // Soft delete filters
            builder.Entity<Employee>().HasQueryFilter(u => u.DeletedAt == null);
            builder.Entity<Role>().HasQueryFilter(r => r.DeletedAt == null);
            builder.Entity<Attendance>().HasQueryFilter(a => a.DeletedAt == null);
            builder.Entity<LeaveRequest>().HasQueryFilter(l => l.DeletedAt == null);
            builder.Entity<Branch>().HasQueryFilter(b => b.DeletedAt == null);
            builder.Entity<DiningTable>().HasQueryFilter(t => t.DeletedAt == null);
            builder.Entity<Dish>().HasQueryFilter(d => d.DeletedAt == null);
            builder.Entity<Order>().HasQueryFilter(o => o.DeletedAt == null);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker
                .Entries()
                .Where(e => e.Entity is BaseEntity && (
                        e.State == EntityState.Added
                        || e.State == EntityState.Modified));

            foreach (var entityEntry in entries)
            {
                ((BaseEntity)entityEntry.Entity).UpdatedAt = DateTime.UtcNow;

                if (entityEntry.State == EntityState.Added)
                {
                    ((BaseEntity)entityEntry.Entity).CreatedAt = DateTime.UtcNow;
                }
            }

            // Handle Employee and Role (IdentityUser/Role don't inherit BaseEntity)
            var identityEntries = ChangeTracker
                .Entries()
                .Where(e => (e.Entity is Employee || e.Entity is Role) && (
                        e.State == EntityState.Added
                        || e.State == EntityState.Modified));

            foreach (var entry in identityEntries)
            {
                if (entry.Entity is Employee u)
                {
                    u.UpdatedAt = DateTime.UtcNow;
                    if (entry.State == EntityState.Added) u.CreatedAt = DateTime.UtcNow;
                }
                else if (entry.Entity is Role r)
                {
                    r.UpdatedAt = DateTime.UtcNow;
                    if (entry.State == EntityState.Added) r.CreatedAt = DateTime.UtcNow;
                }
            }

            // Handle Branch, DiningTable, Dish, Order
            var restaurantEntries = ChangeTracker
                .Entries()
                .Where(e => (e.Entity is Branch || e.Entity is DiningTable || e.Entity is Dish || e.Entity is Order || e.Entity is OrderDetail) && (
                        e.State == EntityState.Added
                        || e.State == EntityState.Modified));

            foreach (var entry in restaurantEntries)
            {
                var now = DateTime.UtcNow;
                if (entry.Entity is Branch br) { br.UpdatedAt = now; if (entry.State == EntityState.Added) br.CreatedAt = now; }
                else if (entry.Entity is DiningTable dt) { dt.UpdatedAt = now; if (entry.State == EntityState.Added) dt.CreatedAt = now; }
                else if (entry.Entity is Dish di) { di.UpdatedAt = now; if (entry.State == EntityState.Added) di.CreatedAt = now; }
                else if (entry.Entity is Order or2) { or2.UpdatedAt = now; if (entry.State == EntityState.Added) or2.CreatedAt = now; }
                else if (entry.Entity is OrderDetail od) { od.UpdatedAt = now; if (entry.State == EntityState.Added) od.CreatedAt = now; }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}