using FleetManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace FleetManagement.Data
{
public class HrDbContext : DbContext
    {
        public HrDbContext(DbContextOptions<HrDbContext> options): base(options)
        {
        }

        public DbSet<Student> Students => Set<Student>();
    }
}
