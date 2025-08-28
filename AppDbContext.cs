using Microsoft.EntityFrameworkCore;
using System;
using ToDoList.Models;

namespace ToDoList
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // THÊM constructor không tham số cho design time
        public AppDbContext() { }

        public DbSet<Todo> ToDos { get; set; }

        // SỬA: Thêm override và if condition
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=localhost,1433;Database=Todos_new;User Id=sa;Password=123123;Trusted_Connection=False;Encrypt=False;"
);
            }
        }

    }
}
