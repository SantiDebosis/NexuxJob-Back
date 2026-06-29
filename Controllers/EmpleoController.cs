using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using NexusJob.Enums;
using NexusJob.Models.Dto;
using NexusJob.Services;
using NexusJob.Utils;

namespace NexusJob.Controllers
{
    [Route("api/empleos")]
    [ApiController]
    [Authorize]
    public class EmpleoController : ControllerBase
    {
        private readonly IEmpleoService _empleoService;

        public EmpleoController(IEmpleoService empleoService)
        {
            _empleoService = empleoService;
        }

        [HttpGet("vacantes")]
        public async Task<ActionResult<List<VacanteDTO>>> GetVacantesActivas()
        {
            return Ok(await _empleoService.GetVacantesActivas());
        }

        [HttpGet("vacantes/{id}")]
        public async Task<ActionResult<VacanteDetailsDTO>> GetVacanteDetails(int id)
        {
            try
            {
                return Ok(await _empleoService.GetVacanteDetails(id));
            }
            catch (HttpResponseError ex)
            {
                return StatusCode((int)ex.StatusCode, new HttpMessage(ex.Message));
            }
        }

        [HttpPost("vacantes")]
        [Authorize(Roles = ROLE.EMPRESA)]
        public async Task<ActionResult> CreateVacante([FromBody] CreateVacanteDTO dto)
        {
            var empresaId = int.Parse(User.FindFirstValue("id") ?? "0");
            await _empleoService.CreateVacante(dto, empresaId);
            return StatusCode((int)HttpStatusCode.Created, new HttpMessage("Vacante creada con éxito."));
        }

        [HttpPost("vacantes/{id}/postularse")]
        [Authorize(Roles = ROLE.CANDIDATO)]
        public async Task<ActionResult<PostulacionResultDTO>> Postularse(int id, [FromBody] PostulacionRequestDTO dto)
        {
            try
            {
                var candidatoId = int.Parse(User.FindFirstValue("id") ?? "0");
                return Ok(await _empleoService.Postularse(id, dto, candidatoId));
            }
            catch (HttpResponseError ex)
            {
                return StatusCode((int)ex.StatusCode, new HttpMessage(ex.Message));
            }
        }

        [HttpGet("mis-postulaciones")]
        [Authorize(Roles = ROLE.CANDIDATO)]
        public async Task<ActionResult> GetMisPostulaciones()
        {
            var candidatoId = int.Parse(User.FindFirstValue("id") ?? "0");
            return Ok(await _empleoService.GetMisPostulaciones(candidatoId));
        }

        [HttpGet("vacantes/{id}/ranking")]
        [Authorize(Roles = ROLE.EMPRESA)]
        public async Task<ActionResult> GetRankingVacante(int id)
        {
            try
            {
                var empresaId = int.Parse(User.FindFirstValue("id") ?? "0");
                return Ok(await _empleoService.GetRankingVacante(id, empresaId));
            }
            catch (HttpResponseError ex)
            {
                return StatusCode((int)ex.StatusCode, new HttpMessage(ex.Message));
            }
        }

        [HttpPatch("postulaciones/{id}/estado")]
        [Authorize(Roles = ROLE.EMPRESA)]
        public async Task<ActionResult> ChangeEstado(int id, [FromBody] ChangeEstadoDTO dto)
        {
            try
            {
                var empresaId = int.Parse(User.FindFirstValue("id") ?? "0");
                await _empleoService.ChangeEstado(id, dto.NuevoEstado, empresaId);
                return Ok(new HttpMessage("Estado de postulación actualizado."));
            }
            catch (HttpResponseError ex)
            {
                return StatusCode((int)ex.StatusCode, new HttpMessage(ex.Message));
            }
        }
    }
}