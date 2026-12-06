using Microsoft.EntityFrameworkCore;
using Wt8RazorPages_pekarskaya.Models;

namespace Wt8RazorPages_pekarskaya.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students { get; set; }
}
