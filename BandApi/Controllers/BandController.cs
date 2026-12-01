using BandApi.BookModels;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BandApi.Controllers
{
    [Route("api/band")]
    [ApiController]
    public class BandController : ControllerBase
    {
        FunnyDatabaseContext context = new FunnyDatabaseContext();

        // GET: api/<BandController>
        //Teljes tábla visszaadása
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(context.Bands.ToList());
        }

        // GET api/<BandController>/5
        // Adott rekord visszaadása
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var band = (from x in context.Bands
                       where x.BandId == id
                       select x).FirstOrDefault();

            if (band == null)
            {
                return NotFound("Nincs zenekar ilyen azonosítóval.");
            }

            return Ok(band);
        }

        // POST api/<BandController>
        // Új rekord felvétele
        [HttpPost]
        public IActionResult Post([FromBody] Band band)
        {
            context.Bands.Add(band);
            context.SaveChanges();

            return Ok(band);
        }

        // PUT api/<BandController>/5
        // Rekord módosítása
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Band value)
        {
            var bandToModify = (from x in context.Bands
                                where x.BandId == id
                                select x).FirstOrDefault();

            if (bandToModify == null)
            {
                return NotFound("Nincs ilyen zenekar.");
            }

            bandToModify.Name = value.Name;
            bandToModify.Genre = value.Genre;
            bandToModify.FormationYear = value.FormationYear;
            bandToModify.IsActive = value.IsActive;
            bandToModify.Country = value.Country;

            context.SaveChanges();
            return Ok("Sikeres módosítás!");
        }

        // DELETE api/<BandController>/5
        // Rekord törlése
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var bandToDelete = (from x in context.Bands
                                where x.BandId == id
                                select x).FirstOrDefault();

            if (bandToDelete == null)
            {
                return NotFound("Nincs ilyen zenekar.");
            }

            context.Bands.Remove(bandToDelete);
            context.SaveChanges();

            return Ok("Sikeres törlés!");
        }
    }
}
