using Microsoft.AspNetCore.Mvc;
using WideWorldImpostersAPI.DTOS.Request;
using WideWorldImpostersAPI.DTOS.Response;
using WideWorldImpostersAPI.Models;
using WideWorldImpostersAPI.Pagination;
using WideWorldImpostersAPI.Service;

namespace WideWorldImpostersAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly IwidService _service;

        public CountryController(IwidService service)
        {
            _service = service;
        }

        // GET api/country
        [HttpGet]
        public async Task<ActionResult<List<CountryResponse>>> GetAll([FromQuery] PaginationRequest pagination)
        {
            var countries = await _service.Listar(pagination);
            return Ok(countries);
        }

        // GET api/country/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CountryResponse>> GetForId(int id)
        {
            if (id <= 0)
                return BadRequest("El id debe ser mayor a 0.");

            var country = await _service.GetforId(id);

            if (country is null)
                return NotFound($"No se encontró el país con id {id}.");

            return Ok(country);
        }

        // PUT api/country/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Actualizar(int id, [FromBody] UpdateRequestCountry dto)
        {
            if (id <= 0)
                return BadRequest("El id debe ser mayor a 0.");

            if (dto is null)
                return BadRequest("El objeto enviado es nulo.");

            var actualizado = await _service.ActualizarCountry(id, dto);

            if (!actualizado)
                return NotFound($"No se pudo actualizar el país con id {id}.");

            return Ok("País actualizado correctamente.");
        }

        // POST api/country
        [HttpPost]
        public async Task<ActionResult<CountryResponse>> Crear([FromBody] CreateCountryRequest dto)
        {
            if (dto is null)
                return BadRequest("El objeto enviado es nulo.");
            try
            {
                var nuevo = await _service.Crear(dto);
                return CreatedAtAction(nameof(GetForId), new { id = nuevo?.CountryId }, nuevo);

            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }  
        }
        [HttpGet("Filtrar")]

        public async Task<ActionResult<List<CountryResponse>>> Filtrar(string nombre,[FromQuery]PaginationRequest pagination)
        {

            var Country = await _service.Filtrar(nombre, pagination);
            return Ok(Country);
        }
        [HttpGet("OrdenarASC")]
        public async Task<ActionResult<List<CountryResponse>>> OrdenarASC([FromQuery]PaginationRequest pagination)
        {
            var C = await _service.OrdenarASC(pagination);
            return Ok(C);
        }
        [HttpGet("OrdenarDesc")]
        public async Task<ActionResult<List<CountryResponse>>> OrdenarDesc([FromQuery]PaginationRequest pagination)
        {
         
            var Countries = await _service.OrdenarDesc(pagination);
            return Ok(Countries);
          
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("El id debe ser mayor a 0");

            var eliminado = await _service.Delete(id);

            if (!eliminado)
                return NotFound($"No se encontro el país con id {id}");

            return Ok("Pais eliminado correctamente");
        }
    }
}
