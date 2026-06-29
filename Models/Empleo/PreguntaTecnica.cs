using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexusJob.Models.Empleo
{
    public class PreguntaTecnica
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int VacanteId { get; set; }

        [Required]
        public string Enunciado { get; set; } = null!;

        [Required]
        public string OpcionA { get; set; } = null!;
        [Required]
        public string OpcionB { get; set; } = null!;
        [Required]
        public string OpcionC { get; set; } = null!;

        [Required]
        public string RespuestaCorrecta { get; set; } = null!; // "A", "B" o "C"
    }
}