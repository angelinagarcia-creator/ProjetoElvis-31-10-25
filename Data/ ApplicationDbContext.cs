using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjetoDoElvis.Models;

namespace ProjetoDoElvis.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Boleto> Boletos { get; set; }  // ✅ DbSet correto
        public DbSet<Morador> Moradores { get; set; }
        public DbSet<Sindico> Sindicos { get; set; }
        public DbSet<Gestor> Gestores { get; set; }
    }
}
