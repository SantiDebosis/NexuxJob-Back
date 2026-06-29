using NexusJob.Config;
using NexusJob.Models.Muro;

namespace NexusJob.Repositories
{
    public interface IComentarioRepository : IRepository<Comentario> { }

    public class ComentarioRepository : Repository<Comentario>, IComentarioRepository
    {
        public ComentarioRepository(ApplicationDbContext db) : base(db) { }
    }
}