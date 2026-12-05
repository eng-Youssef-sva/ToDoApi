using Microsoft.EntityFrameworkCore;
using ToDoApi.Models;

namespace ToDoApi.DataAccess
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<ToDoItem> ToDoItems => Set<ToDoItem>();
    }
}
