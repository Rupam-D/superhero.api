
namespace SuperHero.API.Services
{
    public class SuperHeroService : ISuperHeroService
    {
        public static List<HeroModel> allHeros = new List<HeroModel>
        {
            new HeroModel{Id=1, Name="Rupam", Age=24,City="Blh"},
            new HeroModel {Id=2, Name="Sourav", Age=24, City="Bagna"}
        };
      public List<HeroModel> addHero(string Name, int Age, string City)
        {
            int Id = allHeros.Count();
            HeroModel newHero = new HeroModel { Id = Id + 1, Name = Name, City = City, Age = Age };
            allHeros.Add(newHero);
            return allHeros;
        }

       public HeroModel? deleteHero(int Id)
        {
            HeroModel? hero = allHeros.Find(h => h.Id == Id);
            if (hero == null) return null;
            
            allHeros.RemoveAt(Id - 1);
            return hero;
        }

       public HeroModel? getHeroById(int id)
        {
            HeroModel? myHero = allHeros.Find(x => x.Id == id);
            return myHero;
        }

      public  List<HeroModel> GetSuperHero()
        {
            return allHeros;
        }

       public HeroModel? putHero(int Id, string Name, int Age, string City)
        {
            HeroModel? heroDoc = allHeros.Find(h => h.Id == Id);
            if (heroDoc == null) return null;

            HeroModel hero = new HeroModel { Id = Id, Name = Name, Age = Age, City = City };

            allHeros[Id - 1] = heroDoc;

            return hero;
        }
    }
}
