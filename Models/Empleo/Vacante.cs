using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexusJob.Models.Empleo
{
    public class Vacante
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; } = null!;

        [Required]
        public string Descripcion { get; set; } = null!;

        [Required]
        public string Requisitos { get; set; } = null!;

        [Required]
        public string Modalidad { get; set; } = null!;

        [Required]
        public DateTime FechaCaducidad { get; set; }

        public int EmpresaId { get; set; }
        [ForeignKey("EmpresaId")]
        public User.User Empresa { get; set; } = null!;

        public List<PreguntaTecnica> Preguntas { get; set; } = new();
    }
}