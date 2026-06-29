using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NexusJob.Models.Dto
{
    public class CreatePreguntaDTO
    {
        [Required] public string Enunciado { get; set; } = null!;
        [Required] public string OpcionA { get; set; } = null!;
        [Required] public string OpcionB { get; set; } = null!;
        [Required] public string OpcionC { get; set; } = null!;
        [Required] public string RespuestaCorrecta { get; set; } = null!;
    }

    public class CreateVacanteDTO
    {
        [Required] public string Titulo { get; set; } = null!;
        [Required] public string Descripcion { get; set; } = null!;
        [Required] public string Requisitos { get; set; } = null!;
        [Required] public string Modalidad { get; set; } = null!;
        [Required] public DateTime FechaCaducidad { get; set; }

        [Required]
        [MinLength(5), MaxLength(5)]
        public List<CreatePreguntaDTO> Preguntas { get; set; } = new();
    }

    public class VacanteDTO
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public string Requisitos { get; set; } = null!;
        public string Modalidad { get; set; } = null!;
        public DateTime FechaCaducidad { get; set; }
        public string NombreEmpresa { get; set; } = null!;
    }

    public class VacanteDetailsDTO : VacanteDTO
    {
        public List<PreguntaExamenDTO> Preguntas { get; set; } = new();
    }

    public class PreguntaExamenDTO
    {
        public int Id { get; set; }
        public string Enunciado { get; set; } = null!;
        public string OpcionA { get; set; } = null!;
        public string OpcionB { get; set; } = null!;
        public string OpcionC { get; set; } = null!;
    }

    public class RespuestaCandidatoDTO
    {
        public int PreguntaId { get; set; }
        public string RespuestaSeleccionada { get; set; } = null!;
    }

    public class PostulacionRequestDTO
    {
        [Required] public string TelefonoContacto { get; set; } = null!;
        public string? NotaAdicional { get; set; }
        [Required] public List<RespuestaCandidatoDTO> Respuestas { get; set; } = new();
    }

    public class PostulacionResultDTO
    {
        public int Id { get; set; }
        public int NotaTest { get; set; }
        public string Estado { get; set; } = null!;
    }

    public class ChangeEstadoDTO
    {
        [Required] public string NuevoEstado { get; set; } = null!;
    }
}
