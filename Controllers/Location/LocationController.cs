using FinancesApi.Complements;
using FinancesApi.Data;
using FinancesApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FinancesApi.Controllers.Location
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class LocationController : ControllerBase
    {
        private readonly Context _context;

        public LocationController(Context context)
        {
            _context = context;
        }

        //GET: ../api/Location
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Country>>> GetLocation()
        {
            List<Country> lstCountry = new List<Country>();
            var reg = _context.Country.ToList();
            var cit = _context.Region.ToList();
            foreach (Country country in reg)
            {
                foreach (Region region in cit)
                {
                    List<City> lstCity = _context.City.Where(x => x.RegionId == region.Id).ToList();
                    region.Cities = lstCity;
                }
                List<Region> lstRegion = _context.Region.Where(x => x.CountryId == country.Id).ToList();
                country.Regions = lstRegion;

                lstCountry.Add(country);
            }
            return lstCountry;
        }

        [HttpPost]
        public async Task<ActionResult<ConConection>> PostLocation ([FromBody] ConConection c)
        {
            _context.Country.Add(c.country);
            _context.Region.AddRange(c.region);
            _context.City.AddRange(c.city);
            try
            {
                await _context.SaveChangesAsync();
                return Ok("Objeto creado con exito");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
