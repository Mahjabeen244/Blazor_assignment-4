using Microsoft.EntityFrameworkCore;
using App08_TodoWithDatabase.Models;

namespace App08_TodoWithDatabase.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<TodoTask> Tasks { get; set; }
    }
}