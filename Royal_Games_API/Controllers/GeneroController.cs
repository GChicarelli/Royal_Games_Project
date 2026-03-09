using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Royal_Games_API.Exceptions;
using Royal_Games_API.Applications.Services;
using Royal_Games_API.DTOs.GeneroDto;

namespace Royal_Games_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneroController : ControllerBase
    {
        private readonly GeneroService _service;

        public GeneroController(GeneroService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<LerGeneroDto>> Listar()
        {
            List<LerGeneroDto> Generos = _service.Listar();

            return Ok(Generos);
        }

        [HttpGet("{id}")]
        public ActionResult<LerGeneroDto> ObterPorId(int id)
        {
            LerGeneroDto Genero = _service.ObterPorId(id);

            if (Genero == null)
            {
                return NotFound();
            }

            return Ok(Genero);
        }

        [HttpPost]
        [Authorize]
        public ActionResult Adicionar(CriarGeneroDto criarDto)
        {
            try
            {
                _service.Adicionar(criarDto);

                return StatusCode(201);
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public ActionResult Atualizar(int id, CriarGeneroDto criarDto)
        {
            try
            {
                _service.Atualizar(id, criarDto);

                return NoContent();
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public ActionResult Remover(int id)
        {
            try
            {
                _service.Remover(id);

                return NoContent();
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}