using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SuperHero.API.Services;

namespace SuperHero.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuperHeroController : ControllerBase
    {
       private readonly SuperHeroEfService _service;

    public SuperHeroController(SuperHeroEfService _superHeroService) { _service = _superHeroService; }
        [HttpGet]
        public async Task<ActionResult<List<HeroModel>>> GetSuperHero()
        {
            Console.WriteLine("COmming");
            List < HeroModel > heros= await _service.GetSuperHero();
            return Ok(heros);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HeroModel>> getHeroById(int id)
        {
            HeroModel? myHero = await _service.getHeroById(id);
            if (myHero == null) return NotFound("Hero not found by this Id");

            return Ok(myHero);
        }

        [HttpPost]
        public async Task<ActionResult<List<HeroModel>>> addHero(string Name, int Age, string City)
        {
            List<HeroModel> allHeros=await _service.addHero(Name, Age, City);
            return Ok(allHeros);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<HeroModel>> putHero(int Id, string Name, int Age, string City)
        {


            HeroModel? myHero = await _service.putHero(Id, Name, Age, City);
            if (myHero == null) return NotFound("Hero not found using the Id");

            return Ok(myHero);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<HeroModel>> deleteHero(int Id)
        {
            HeroModel? myHero = await _service.deleteHero(Id);
            if (myHero == null) return NotFound("HEro Not found with this Id");

            return NoContent();
        }
    }
}
