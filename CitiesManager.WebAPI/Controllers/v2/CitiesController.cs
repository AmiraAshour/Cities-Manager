using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CitiesManager.WebAPI.DatabaseContext;
using CitiesManager.WebAPI.Model;

namespace CitiesManager.WebAPI.Controllers.v2
{
  [ApiVersion("2.0")]
  public class CitiesController : CustomControllerBase
  {
    private readonly ApplicationDbContext _context;

    public CitiesController(ApplicationDbContext context)
    {
      _context = context;
    }
    /// <summary>
    /// to get list of cities (incloud city name only) from table city
    /// </summary>
    /// <returns>List of cities</returns>
    // GET: api/Cities
    [HttpGet]
    //[Produces("application/xml")]
    public async Task<ActionResult<IEnumerable<string?>>> GetCities()
    {

      return await _context.Cities
        .OrderBy(x => x.CityName)
        .Select(x => x.CityName)
        .ToListAsync();
    }


  }
}
