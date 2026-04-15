namespace SuperHero.API.Services
{
    public interface ISuperHeroEfService
    {
        Task<List<HeroModel>> GetSuperHero();
       Task< HeroModel?> getHeroById(int id);
       Task< List<HeroModel>> addHero(string Name, int Age, string City);
       Task< HeroModel?> putHero(int Id, string Name, int Age, string City);

      Task<HeroModel?> deleteHero(int Id);
    }
}
