using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using NexusJob.Models.Dto;
using NexusJob.Models.Empleo;
using NexusJob.Repositories;
using NexusJob.Utils;

namespace NexusJob.Services
{
    public interface IEmpleoService
    {
        Task<List<VacanteDTO>> GetVacantesActivas();
        Task<VacanteDetailsDTO> GetVacanteDetails(int id);
        Task CreateVacante(CreateVacanteDTO dto, int empresaId);
        Task<PostulacionResultDTO> Postularse(int vacanteId, PostulacionRequestDTO dto, int candidatoId);
        Task<object> GetMisPostulaciones(int candidatoId);
        Task<object> GetRankingVacante(int vacanteId, int empresaId);
        Task ChangeEstado(int postulacionId, string nuevoEstado, int empresaId);
    }

    public class EmpleoService : IEmpleoService
    {
        private readonly IVacanteRepository _vacanteRepo;
        private readonly IPostulacionRepository _postulacionRepo;

        public EmpleoService(IVacanteRepository vacanteRepo, IPostulacionRepository postulacionRepo)
        {
            _vacanteRepo = vacanteRepo;
            _postulacionRepo = postulacionRepo;
        }

        public async Task<List<VacanteDTO>> GetVacantesActivas()
        {
            var vacantes = await _vacanteRepo.GetVacantesActivasAsync();
            return vacantes.Select(v => new VacanteDTO
            {
                Id = v.Id,
                Titulo = v.Titulo,
                Descripcion = v.Descripcion,
                Requisitos = v.Requisitos,
                Modalidad = v.Modalidad,
                FechaCaducidad = v.FechaCaducidad,
                NombreEmpresa = v.Empresa.NombreEmpresa ?? v.Empresa.UserName
            }).ToList();
        }

        public async Task<VacanteDetailsDTO> GetVacanteDetails(int id)
        {
            var vacante = await _vacanteRepo.GetVacanteConDetallesAsync(id);
            if (vacante == null) throw new HttpResponseError(HttpStatusCode.NotFound, "Vacante no encontrada.");

            return new VacanteDetailsDTO
            {
                Id = vacante.Id,
                Titulo = vacante.Titulo,
                Descripcion = vacante.Descripcion,
                Requisitos = vacante.Requisitos,
                Modalidad = vacante.Modalidad,
                FechaCaducidad = vacante.FechaCaducidad,
                NombreEmpresa = vacante.Empresa.NombreEmpresa ?? vacante.Empresa.UserName,
                Preguntas = vacante.Preguntas.Select(p => new PreguntaExamenDTO
                {
                    Id = p.Id,
                    Enunciado = p.Enunciado,
                    OpcionA = p.OpcionA,
                    OpcionB = p.OpcionB,
                    OpcionC = p.OpcionC
                }).ToList()
            };
        }

        public async Task CreateVacante(CreateVacanteDTO dto, int empresaId)
        {
            var nuevaVacante = new Vacante
            {
                Titulo = dto.Titulo,
                Descripcion = dto.Descripcion,
                Requisitos = dto.Requisitos,
                Modalidad = dto.Modalidad,
                FechaCaducidad = dto.FechaCaducidad,
                EmpresaId = empresaId,
                Preguntas = dto.Preguntas.Select(p => new PreguntaTecnica
                {
                    Enunciado = p.Enunciado,
                    OpcionA = p.OpcionA,
                    OpcionB = p.OpcionB,
                    OpcionC = p.OpcionC,
                    RespuestaCorrecta = p.RespuestaCorrecta.ToUpper()
                }).ToList()
            };

            await _vacanteRepo.CreateOneAsync(nuevaVacante);
        }

        public async Task<PostulacionResultDTO> Postularse(int vacanteId, PostulacionRequestDTO dto, int candidatoId)
        {
            if (await _postulacionRepo.ExistePostulacionAsync(vacanteId, candidatoId))
                throw new HttpResponseError(HttpStatusCode.BadRequest, "Ya te has postulado a esta oferta.");

            var vacante = await _vacanteRepo.GetVacanteConDetallesAsync(vacanteId);
            if (vacante == null) throw new HttpResponseError(HttpStatusCode.NotFound, "Vacante no válida.");

            int nota = dto.Respuestas.Count(r =>
            {
                var p = vacante.Preguntas.FirstOrDefault(x => x.Id == r.PreguntaId);
                return p != null && p.RespuestaCorrecta.Trim().ToUpper() == r.RespuestaSeleccionada.Trim().ToUpper();
            });

            var postulacion = new Postulacion
            {
                VacanteId = vacanteId,
                CandidatoId = candidatoId,
                TelefonoContacto = dto.TelefonoContacto,
                NotaAdicional = dto.NotaAdicional,
                NotaTest = nota,
                Estado = "En revision"
            };

            await _postulacionRepo.CreateOneAsync(postulacion);
            return new PostulacionResultDTO { Id = postulacion.Id, NotaTest = nota, Estado = postulacion.Estado };
        }

        public async Task<object> GetMisPostulaciones(int candidatoId)
        {
            var historial = await _postulacionRepo.GetPostulacionesPorCandidatoAsync(candidatoId);
            return historial.Select(p => new
            {
                p.Id,
                VacanteTitulo = p.Vacante.Titulo,
                Empresa = p.Vacante.Empresa.NombreEmpresa ?? p.Vacante.Empresa.UserName,
                p.NotaTest,
                p.Estado,
                p.FechaPostulacion
            }).ToList();
        }

        public async Task<object> GetRankingVacante(int vacanteId, int empresaId)
        {
            var vacante = await _vacanteRepo.GetOneAsync(v => v.Id == vacanteId);
            if (vacante == null || vacante.EmpresaId != empresaId) throw new HttpResponseError(HttpStatusCode.Forbidden, "No autorizado.");

            var ranking = await _postulacionRepo.GetRankingPorVacanteAsync(vacanteId);
            return ranking.Select(p => new
            {
                p.Id,
                p.NotaTest,
                p.Estado,
                Candidato = new
                {
                    p.Candidato.Id,
                    p.Candidato.UserName,
                    p.Candidato.Email,
                    p.Candidato.Apellido,
                    p.Candidato.Especialidad,
                    p.Candidato.PortfolioUrl,
                    p.Candidato.CvPdfUrl
                }
            }).ToList();
        }

        public async Task ChangeEstado(int postulacionId, string nuevoEstado, int empresaId)
        {
            var postulacion = await _postulacionRepo.GetPostulacionConVacanteAsync(postulacionId);
            if (postulacion == null) throw new HttpResponseError(HttpStatusCode.NotFound, "Postulación no encontrada.");
            if (postulacion.Vacante.EmpresaId != empresaId) throw new HttpResponseError(HttpStatusCode.Forbidden, "No autorizado.");

            postulacion.Estado = nuevoEstado;
            await _postulacionRepo.UpdateOneAsync(postulacion);
        }
    }
}
