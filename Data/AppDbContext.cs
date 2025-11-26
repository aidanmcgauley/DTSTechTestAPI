using DTSTechTest.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;


namespace DTSTechTest.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<TaskItem> Tasks { get; set; }
    }
}
