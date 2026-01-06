using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WideWorldImpostersAPI.DTOS.Request;
using WideWorldImpostersAPI.DTOS.Response;
using WideWorldImpostersAPI.Pagination;
using WideWorldImpostersAPI.Service;


namespace WideWorldImpostersAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IpersonService _Service;
        public PersonController(IpersonService service)
        {
            _Service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<PersonResponse>>> Obtener([FromQuery] PaginationRequest pagination)
        {
            var people = await _Service.GetAsync(pagination);
            return Ok(people);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> ObtenerporId(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            var people = await _Service.GetIdAsync(id);
            if (people == null)
            {
                return NotFound();
            }
            return Ok(people);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<PersonResponse>> Actualizar(int id, [FromForm] UpdatePersonDto dto)
        {
            if (id <= 0)
                return BadRequest();
            if (dto is null)
            {
                return BadRequest();
            }
            var People = await _Service.ActualizarAsync(id, dto);
           if (!People)
                return NotFound();
            return Ok();


        }
        [HttpGet("filtrar")]
        public async Task<ActionResult<List<PersonResponse>>> Filtrar(string nombre, [FromQuery] PaginationRequest pagination)
        {
            var People = await _Service.FiltrarAsync(nombre, pagination);
            return Ok(People);
        }
        [HttpGet("OrdenarAsc")]
        public async Task<ActionResult<List<PersonResponse>>> OrdenarAsc([FromQuery] PaginationRequest pagination)
        {
            var peo = await _Service.OrdenarAscAsync(pagination);
            return Ok(peo);
        }
        [HttpGet("OrdenarDesc")]
        public async Task<ActionResult<List<PersonResponse>>> OrdenarDesc([FromQuery] PaginationRequest pagination)
        {
            var p = await _Service.OrdenarDescAsync(pagination);
            return Ok(p);
        }
        [HttpPost]
        public async Task<ActionResult> Crear([FromForm] CreatePersonRerquestDto dto)
        {
            if (dto is null)
            {
                return BadRequest();
            }
            try
            {
                var nuevo = await _Service.CrearAsync(dto);
                return Ok(nuevo);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }
    }
}
