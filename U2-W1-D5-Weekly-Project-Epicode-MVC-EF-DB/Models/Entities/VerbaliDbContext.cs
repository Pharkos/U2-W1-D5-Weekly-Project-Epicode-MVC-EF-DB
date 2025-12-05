using Microsoft.EntityFrameworkCore;

namespace U2_W1_D5_Weekly_Project_Epicode_MVC_EF_DB.Models.Entities
{
    public class VerbaliDbContext : DbContext
    {
        public VerbaliDbContext(DbContextOptions<VerbaliDbContext> options) : base(options)
        {

        }

        public DbSet<Violazione> Violazioni { get; set; }
        public DbSet<Trasgressore> Trasgressori { get; set; }
        public DbSet<Verbale> Verbali { get; set; }

    }
}
