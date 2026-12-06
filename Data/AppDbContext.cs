using Microsoft.EntityFrameworkCore;
using Wt12Auth_pekarskaya.Models;

namespace Wt12Auth_pekarskaya.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students { get; set; }
    public DbSet<User> Users { get; set; }
}
