using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using NexusJob.Enums;
using NexusJob.Models.Muro;
using NexusJob.Services;
using NexusJob.Utils;

namespace NexusJob.Controllers
{
    [Route("api/muro")]
    [ApiController]
    [Authorize]
    public class MuroController : ControllerBase
    {
        private readonly IMuroService _muroService;

        public MuroController(IMuroService muroService)
        {
            _muroService = muroService;
        }

        [HttpGet]
        public async Task<ActionResult> GetFeed()
        {
            return Ok(await _muroService.GetFeed());
        }

        [HttpPost]
        public async Task<ActionResult> CrearPublicacion([FromBody] Publicacion req)
        {
            var userId = int.Parse(User.FindFirstValue("id") ?? "0");
            await _muroService.CrearPublicacion(req, userId);
            return Ok(new HttpMessage("Publicación creada."));
        }

        [HttpPost("{id}/comentarios")]
        public async Task<ActionResult> Comentar(int id, [FromBody] Comentario req)
        {
            var userId = int.Parse(User.FindFirstValue("id") ?? "0");
            await _muroService.Comentar(id, req, userId);
            return Ok(new HttpMessage("Comentario añadido."));
        }

        [HttpDelete("publicaciones/{id}")]
        [Authorize(Roles = ROLE.ADMIN)]
        public async Task<ActionResult> ModerarPublicacion(int id)
        {
            await _muroService.ModerarPublicacion(id);
            return Ok(new HttpMessage("Contenido removido por moderación."));
        }
    }
}