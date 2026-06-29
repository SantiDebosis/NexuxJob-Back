using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NexusJob.Config;
using NexusJob.Models.Muro;

namespace NexusJob.Repositories
{
    public interface IMuroRepository : IRepository<Publicacion>
    {
        Task<IEnumerable<Publicacion>> GetFeedCompletoAsync();
    }

    public class MuroRepository : Repository<Publicacion>, IMuroRepository
    {
        public MuroRepository(ApplicationDbContext db) : base(db) { }

        public async Task<IEnumerable<Publicacion>> GetFeedCompletoAsync()
        {
            return await dbSet
                .Include(p => p.Autor)
                .Include(p => p.Comentarios).ThenInclude(c => c.Autor)
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();
        }
    }
}