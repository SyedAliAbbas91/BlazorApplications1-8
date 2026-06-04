using Microsoft.EntityFrameworkCore;
using BlazorApp8.Models;

namespace BlazorApp8.Data 
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TodoTask> TodoTasks { get; set; }
    }
}