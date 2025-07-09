using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CitiesManager.WebAPI.DatabaseContext;
using CitiesManager.WebAPI.Model;

namespace CitiesManager.WebAPI.Controllers.v1
{
  [ApiVersion("1.0")]
  public class CitiesController : CustomControllerBase
  {
    private readonly ApplicationDbContext _context;

    public CitiesController(ApplicationDbContext context)
    {
      _context = context;
    }
    /// <summary>
    /// to get list of cities (incloud city name, city id) from table city
    /// </summary>
    /// <returns>List of cities</returns>
    // GET: api/Cities
    [HttpGet]
    //[Produces("application/xml")]
    public async Task<ActionResult<IEnumerable<City>>> GetCities()
    {

      return await _context.Cities.OrderBy(x => x.CityName).ToListAsync();
    }

    // GET: api/Cities/5
    [HttpGet("{cityID}")]
    public async Task<ActionResult<City>> GetCity(Guid cityID)
    {

      var city = await _context.Cities.FindAsync(cityID);

      if (city == null)
      {
        return Problem(detail: "Invalid cityID ", title: "City search", statusCode: 400);
      }

      return city;
    }

    // PUT: api/Cities/5
    [HttpPut("{cityID}")]
    public async Task<IActionResult> PutCity(Guid cityID, City city)
    {
      if (cityID != city.CityID)
      {
        return BadRequest();
      }

      var existingCity = await _context.Cities.FindAsync(cityID);
      if (existingCity == null)
      {
        return NotFound();
      }
      existingCity.CityName = city.CityName;
      try
      {
        await _context.SaveChangesAsync();
      }
      catch (DbUpdateConcurrencyException)
      {
        if (!CityExists(cityID))
        {
          return NotFound();
        }
        else
        {
          throw;
        }
      }

      return NoContent();
    }

    // POST: api/Cities
    [HttpPost]
    public async Task<ActionResult<City>> PostCity(City city)
    {
      if (_context.Cities == null)
      {
        return Problem("Entity set 'ApplicationDbContext.Cities'  is null.");
      }
      _context.Cities.Add(city);
      await _context.SaveChangesAsync();

      return CreatedAtAction("GetCity", new { cityID = city.CityID }, city);
    }

    // DELETE: api/Cities/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCity(Guid id)
    {
      if (_context.Cities == null)
      {
        return NotFound();
      }
      var city = await _context.Cities.FindAsync(id);
      if (city == null)
      {
        return NotFound();
      }

      _context.Cities.Remove(city);
      await _context.SaveChangesAsync();

      return NoContent();
    }

    private bool CityExists(Guid id)
    {
      return (_context.Cities?.Any(e => e.CityID == id)).GetValueOrDefault();
    }
  }
}
