using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using fs_2025_assessment_1_77681.Models;
using fs_2025_assessment_1_77681.Services;

namespace fs_2025_assessment_1_77681.Controllers
{
    //I'm marking this class as an API controller
    [ApiController]

    //I define version V1 of this API
    [ApiVersion("1.0")]

    //Base route of the endpoints: /api/v1/stations
    [Route("api/v{version:apiVersion}/stations")]
    public class StationsController : ControllerBase
    {
        private readonly IStationService _stationService;

        //It is a constructor that receives the service via dependency injection.
        public StationsController(IStationService stationService)
        {
            _stationService = stationService;
        }

        // GET api/v1/stations
        //Returns stations with filters, search, sorting, and pagination

        [HttpGet]
        public ActionResult<IEnumerable<Station>> GetStations(
            [FromQuery] string? status,           // Filtrar por OPEN / CLOSED
            [FromQuery] int? minBikes,           // Mínimo de bicis disponibles
            [FromQuery(Name = "q")] string? query, // Búsqueda por nombre/dirección
            [FromQuery] string? sort,            // Ordenar por name / availableBikes / occupancy
            [FromQuery] string? dir,             // asc / desc
            [FromQuery] int page = 1,            // Página por defecto = 1
            [FromQuery] int pageSize = 20)       // Tamaño de página por defecto = 20
        {
            //This calls the service to apply the logic
            var stations = _stationService.GetStationsFiltered(
                status,
                minBikes,
                query,
                sort,
                dir,
                page,
                pageSize);

            return Ok(stations); //Returns 200 OK with the filtered list
        }


        // GET api/v1/stations/{number}
        // You get a station by your number

        [HttpGet("{number:int}")]
        public ActionResult<Station> GetStationByNumber(int number)
        {
            var station = _stationService.GetStationByNumber(number);

            if (station == null)
            {
                return NotFound(); 
            }

            return Ok(station); // Return the found station
        }


        // GET api/v1/stations/summary
        // Returns global statistics for the dataset

        [HttpGet("summary")]
        public ActionResult<StationSummaryDto> GetSummary()
        {
            var summary = _stationService.GetSummary();
            return Ok(summary); 
        }

        // POST api/v1/stations
        // Create a new station
        
        [HttpPost]
        public ActionResult<Station> CreateStation([FromBody] Station station)
        {
            if (station == null)
            {
                return BadRequest("Station body is required."); 
            }

            try
            {
                var created = _stationService.CreateStation(station);

                // Returns 201 Created + location of the created resource
                return CreatedAtAction(
                    nameof(GetStationByNumber),               
                    new { number = created.Number, version = "1.0" },
                    created);
            }
            catch (InvalidOperationException ex)
            {
                
                return Conflict(new { message = ex.Message });
            }
        }

        // PUT api/v1/stations/{number}
        // Upgrade an existing station

        [HttpPut("{number:int}")]
        public ActionResult<Station> UpdateStation(int number, [FromBody] Station station)
        {
            if (station == null)
            {
                return BadRequest("Station body is required."); 
            }

            var updated = _stationService.UpdateStation(number, station);

            if (updated == null)
            {
                return NotFound(); // 404 si no existe la estación a actualizar
            }

            return Ok(updated); // 200 OK con la estación actualizada
        }
    }
}
