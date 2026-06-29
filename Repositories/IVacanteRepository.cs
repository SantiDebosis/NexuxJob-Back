using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NexusJob.Config;
using NexusJob.Models.Empleo;

namespace NexusJob.Repositories
{
    public interface IVacanteRepository : IRepository<Vacante>
    {
        Task<IEnumerable<Vacante>> GetVacantesActivasAsync();
        Task<Vacante> GetVacanteConDetallesAsync(int id);
    }

    public class VacanteRepository : Repository<Vacante>, IVacanteRepository
    {
        public VacanteRepository(ApplicationDbContext db) : base(db) { }

        public async Task<IEnumerable<Vacante>> GetVacantesActivasAsync()
        {
            return await dbSet
                .Include(v => v.Empresa)
                .Where(v => v.FechaCaducidad > DateTime.UtcNow)
                .ToListAsync();
        }

        public async Task<Vacante> GetVacanteConDetallesAsync(int id)
        {
            return await dbSet
                .Include(v => v.Preguntas)
                .Include(v => v.Empresa)
                .FirstOrDefaultAsync(v => v.Id == id);
        }
    }
}