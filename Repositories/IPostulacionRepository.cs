using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NexusJob.Config;
using NexusJob.Models.Empleo;

namespace NexusJob.Repositories
{
    public interface IPostulacionRepository : IRepository<Postulacion>
    {
        Task<IEnumerable<Postulacion>> GetPostulacionesPorCandidatoAsync(int candidatoId);
        Task<IEnumerable<Postulacion>> GetRankingPorVacanteAsync(int vacanteId);
        Task<Postulacion> GetPostulacionConVacanteAsync(int id);
        Task<bool> ExistePostulacionAsync(int vacanteId, int candidatoId);
    }

    public class PostulacionRepository : Repository<Postulacion>, IPostulacionRepository
    {
        public PostulacionRepository(ApplicationDbContext db) : base(db) { }

        public async Task<IEnumerable<Postulacion>> GetPostulacionesPorCandidatoAsync(int candidatoId)
        {
            return await dbSet
                .Include(p => p.Vacante).ThenInclude(v => v.Empresa)
                .Where(p => p.CandidatoId == candidatoId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Postulacion>> GetRankingPorVacanteAsync(int vacanteId)
        {
            return await dbSet
                .Include(p => p.Candidato)
                .Where(p => p.VacanteId == vacanteId)
                .OrderByDescending(p => p.NotaTest)
                .ToListAsync();
        }

        public async Task<Postulacion> GetPostulacionConVacanteAsync(int id)
        {
            return await dbSet
                .Include(p => p.Vacante)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> ExistePostulacionAsync(int vacanteId, int candidatoId)
        {
            return await dbSet.AnyAsync(p => p.VacanteId == vacanteId && p.CandidatoId == candidatoId);
        }
    }
}