using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexusJob.Models.Empleo
{
    public class Postulacion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int VacanteId { get; set; }
        [ForeignKey("VacanteId")]
        public Vacante Vacante { get; set; } = null!;

        public int CandidatoId { get; set; }
        [ForeignKey("CandidatoId")]
        public User.User Candidato { get; set; } = null!;

        [Required]
        public string TelefonoContacto { get; set; } = null!;
        public string? NotaAdicional { get; set; }

        public int NotaTest { get; set; }

        [Required]
        public string Estado { get; set; } = "En revision";

        public DateTime FechaPostulacion { get; set; } = DateTime.UtcNow;
    }
}
