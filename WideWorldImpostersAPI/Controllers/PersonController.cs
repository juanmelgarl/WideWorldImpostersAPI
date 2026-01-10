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
        private readonly IpersonCommandService _Icommand;
        private readonly IpersonQueryService _IQuery;
        public PersonController(IpersonCommandService icommand,IpersonQueryService Iquery)
        {
             _Icommand = icommand;
            _IQuery = Iquery;
        }

        [HttpGet]
        public async Task<ActionResult<List<PersonResponse>>> Obtener([FromQuery] PaginationRequest pagination)
        {
            var people = await _IQuery.GetAsync(pagination);
            return Ok(people);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> ObtenerporId(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); 
            }
            if (id <= 0)
            {
                return BadRequest();
            }
            var people = await _IQuery.GetIdAsync(id);
            if (people == null)
            {
                return NotFound();
            }
            return Ok(people);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<PersonResponse>> Actualizar(int id, [FromForm] UpdatePersonDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (id <= 0)
                return BadRequest();
            if (dto is null)
            {
                return BadRequest();
            }
            var People = await _Icommand.ActualizarAsync(id, dto);
           if (!People)
                return NotFound();
            return Ok();


        }
        [HttpGet("filtrar")]
        public async Task<ActionResult<List<PersonResponse>>> Filtrar(string nombre, [FromQuery] PaginationRequest pagination)
        {
            var People = await _IQuery.FiltrarAsync(nombre, pagination);
            return Ok(People);
        }
        [HttpGet("OrdenarAsc")]
        public async Task<ActionResult<List<PersonResponse>>> OrdenarAsc([FromQuery] PaginationRequest pagination)
        {
            var peo = await _IQuery.OrdenarAscAsync(pagination);
            return Ok(peo);
        }
        [HttpGet("OrdenarDesc")]
        public async Task<ActionResult<List<PersonResponse>>> OrdenarDesc([FromQuery] PaginationRequest pagination)
        {
            var p = await _IQuery.OrdenarDescAsync(pagination);
            return Ok(p);
        }
        [HttpPost]
        public async Task<ActionResult> Crear([FromForm] CreatePersonRerquestDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (dto is null)
            {
                return BadRequest();
            }
            try
            {
                var nuevo = await  _Icommand.CrearAsync(dto);
                return Ok(nuevo);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }
    }
}
