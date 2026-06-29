using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using NexusJob.Enums;
using NexusJob.Services;
using NexusJob.Utils;

namespace NexusJob.Controllers
{
    [Route("api/admin")]
    [ApiController]
    [Authorize(Roles = ROLE.ADMIN)]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("usuarios")]
        public async Task<ActionResult> GetUsuarios()
        {
            return Ok(await _adminService.GetAllUsuarios());
        }

        [HttpDelete("usuarios/{id}")]
        public async Task<ActionResult> DeleteUsuario(int id)
        {
            await _adminService.DeleteUsuario(id);
            return Ok(new HttpMessage("El perfil ha sido removido definitivamente."));
        }

        [HttpGet("estadisticas")]
        public async Task<ActionResult> GetEstadisticas()
        {
            return Ok(await _adminService.GetEstadisticas());
        }
    }
}