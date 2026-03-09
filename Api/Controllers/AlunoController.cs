using Microsoft.AspNetCore.Mvc;
using api_hexagonal.Interfaces.IServices;
using api_hexagonal.DTO;
using api_hexagonal.Domain;

namespace api_hexagonal.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunoController : ControllerBase
    {
        private readonly IAlunoService _service;

        public AlunoController(IAlunoService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAlunos()
        {
            List<Aluno> alunos = this._service.GetList();
            return Ok(alunos);
        }

        [HttpGet("{id}")]
        public IActionResult GetAlunoById([FromRoute] Guid id)
        {
            Aluno aluno = this._service.GetAlunoById(id);
            if (aluno == null) return NotFound();
            return Ok(aluno);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateAlunoDTO aluno)
        {
            try
            {
                this._service.Matricular(aluno);
                return Created("", aluno);
            }
            catch (Exception ex) {
                return BadRequest(ex.Message);
            }
         }
    }
}
