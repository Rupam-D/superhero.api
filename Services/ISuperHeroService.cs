namespace SuperHero.API.Services
{
    public interface ISuperHeroService
    {
        List<HeroModel> GetSuperHero();
        HeroModel? getHeroById(int id);
        List<HeroModel> addHero(string Name, int Age, string City);
        HeroModel? putHero(int Id, string Name, int Age, string City);

        HeroModel? deleteHero(int Id);

    }
}
