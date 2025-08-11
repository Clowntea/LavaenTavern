using LavaenTavern.Models;
using Microsoft.EntityFrameworkCore;

public class TavernContext : DbContext
{
    public TavernContext(DbContextOptions<TavernContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
}