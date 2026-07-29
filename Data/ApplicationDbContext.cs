using Ecommerce.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    //El constructor recibe las configuraciones (como la conexion)
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :
        base(options)
    {
    }

    // Aqui definimos las tablas. DbSet<Libros> creara una tabla llamada "Libros"
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<ApplicationUser> ApplicationUsers { get; set; }
}
