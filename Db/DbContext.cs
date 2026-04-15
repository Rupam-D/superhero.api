
namespace SuperHero.API.Db
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> option):base(option)
        {
            
        }

       public DbSet<HeroModel> Heroes { get; set; }
    }
}
