using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NexusJob.Models.Muro;
using NexusJob.Repositories;

namespace NexusJob.Services
{
    public interface IMuroService
    {
        Task<object> GetFeed();
        Task CrearPublicacion(Publicacion req, int userId);
        Task Comentar(int publicacionId, Comentario req, int userId);
        Task ModerarPublicacion(int id);
    }

    public class MuroService : IMuroService
    {
        private readonly IMuroRepository _muroRepo;
        private readonly IComentarioRepository _comentarioRepo;

        public MuroService(IMuroRepository muroRepo, IComentarioRepository comentarioRepo)
        {
            _muroRepo = muroRepo;
            _comentarioRepo = comentarioRepo;
        }

        public async Task<object> GetFeed()
        {
            var publicaciones = await _muroRepo.GetFeedCompletoAsync();
            return publicaciones.Select(p => new
            {
                p.Id,
                p.ContenidoTexto,
                p.ArchivoOrImagenUrl,
                p.FechaCreacion,
                Autor = p.Autor.NombreEmpresa ?? p.Autor.UserName,
                Comentarios = p.Comentarios.Select(c => new
                {
                    c.Id,
                    c.ContenidoTexto,
                    c.FechaCreacion,
                    Autor = c.Autor.NombreEmpresa ?? c.Autor.UserName
                })
            }).ToList();
        }

        public async Task CrearPublicacion(Publicacion req, int userId)
        {
            req.AutorId = userId;
            await _muroRepo.CreateOneAsync(req);
        }

        public async Task Comentar(int publicacionId, Comentario req, int userId)
        {
            req.PublicacionId = publicacionId;
            req.AutorId = userId;
            await _comentarioRepo.CreateOneAsync(req);
        }

        public async Task ModerarPublicacion(int id)
        {
            var pub = await _muroRepo.GetOneAsync(p => p.Id == id);
            if (pub != null)
            {
                await _muroRepo.DeleteOneAsync(pub);
            }
        }
    }
}