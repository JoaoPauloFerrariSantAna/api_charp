using API1.Models;
using Microsoft.EntityFrameworkCore;

namespace API1.Data;

public class DataContext : DbContext
{
    public DbSet<Todo> Todos { get; set; }

    public DataContext(DbContextOptions options) : base(options) { }
}
