
using SuperHero.API.Db;

namespace SuperHero.API.Services
{
    public class SuperHeroEfService : ISuperHeroEfService
    {
        private readonly AppDbContext _context;

        public SuperHeroEfService(AppDbContext dbc)
        {
            this._context = dbc;
        }
        public async Task<List<HeroModel>> addHero(string Name, int Age, string City)
        {
            List<HeroModel> allHeros=await _context.Heroes.ToListAsync();
            HeroModel heroModel = new HeroModel{ Name=Name, Age=Age, City=City};
            _context.Heroes.Add(heroModel);
           await _context.SaveChangesAsync();

            return await _context.Heroes.ToListAsync();

        }

        public async Task<HeroModel?> deleteHero(int Id)
        {
            HeroModel? heroDoc = await _context.Heroes.FindAsync(Id);
            if (heroDoc == null) return null;

            _context.Heroes.Remove(heroDoc);
            await _context.SaveChangesAsync();

            return heroDoc;
        }

        public async Task<HeroModel?> getHeroById(int id)
        {
            return await _context.Heroes.FindAsync(id);
        }

        public async Task<List<HeroModel>> GetSuperHero()
        {
            Console.WriteLine(await _context.Heroes.ToListAsync());
            return await _context.Heroes.ToListAsync();
        }

        public async Task<HeroModel?> putHero(int Id, string Name, int Age, string City)
        {
            HeroModel? heroDoc= await _context.Heroes.FindAsync(Id);
            if (heroDoc == null) return null;

            heroDoc.Name = Name;
            heroDoc.Age = Age;
            heroDoc.City = City;

            await _context.SaveChangesAsync();

            return await _context.Heroes.FindAsync(heroDoc.Id);
        }
    }
}
