using Microsoft.EntityFrameworkCore;
namespace KanbanSite.Data

{
    public class AppDbContext : DbContext
    {

        public AppDbContext( DbContextOptions<AppDbContext> options) : base(options)
        {
        }


        public DbSet<Models.AtividadeModel> Atividades { get; set; }
        public DbSet<Models.StatusModel> Status { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Models.StatusModel>()
                .HasData(
                    new Models.StatusModel { Id = 1, Nome = "Pendente" },
                    new Models.StatusModel { Id = 2, Nome = "Em Progresso" },
                    new Models.StatusModel { Id = 3, Nome = "Conclído" }
                );
            base.OnModelCreating(modelBuilder);
        }
    }
}
