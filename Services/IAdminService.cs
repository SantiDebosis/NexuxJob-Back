using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NexusJob.Models.User;
using NexusJob.Repositories;

namespace NexusJob.Services
{
    public interface IAdminService
    {
        Task<IEnumerable<User>> GetAllUsuarios();
        Task DeleteUsuario(int id);
        Task<object> GetEstadisticas();
    }

    public class AdminService : IAdminService
    {
        private readonly IUserRepository _userRepo;
        private readonly IVacanteRepository _vacanteRepo;
        private readonly IPostulacionRepository _postulacionRepo;

        public AdminService(IUserRepository userRepo, IVacanteRepository vacanteRepo, IPostulacionRepository postulacionRepo)
        {
            _userRepo = userRepo;
            _vacanteRepo = vacanteRepo;
            _postulacionRepo = postulacionRepo;
        }

        public async Task<IEnumerable<User>> GetAllUsuarios()
        {
            return await _userRepo.GetAllAsync();
        }

        public async Task DeleteUsuario(int id)
        {
            var user = await _userRepo.GetOneAsync(u => u.Id == id);
            if (user != null)
            {
                await _userRepo.DeleteOneAsync(user);
            }
        }

        public async Task<object> GetEstadisticas()
        {
            var vacantes = await _vacanteRepo.GetAllAsync();
            var postulaciones = await _postulacionRepo.GetAllAsync();

            return new
            {
                TotalVacantes = vacantes.Count(),
                TotalPostulaciones = postulaciones.Count(),
                PostulacionesAceptadas = postulaciones.Count(p => p.Estado == "Aceptada")
            };
        }
    }
}
