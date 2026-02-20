using CrudContctosMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudContctosMVC.Data
{
    public class ApplicationDbContext : DbContext

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
      
            : base(options)
        {
            
        }

        public DbSet<Contacto> Contactos { get; set; }

    }
}
