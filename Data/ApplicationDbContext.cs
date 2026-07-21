using FleetManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace FleetManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Note> Notes => Set<Note>();

        public DbSet<Employee> Employees {  get; set; }

        public DbSet<SyncEmployeeLog> SyncEmployeeLogs => Set<SyncEmployeeLog>();
    }
}
