using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexusJob.Models.User
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string UserName { get; set; } = null!;

        [Required]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        // Campos Candidato (RF-C01, RF-C02)
        public string? Apellido { get; set; }
        public string? FotoPerfilUrl { get; set; }
        public string? Ubicacion { get; set; }
        public string? Especialidad { get; set; }
        public string? PortfolioUrl { get; set; }
        public string? CvPdfUrl { get; set; }

        // Campos Empresa (RF-E01)
        public string? NombreEmpresa { get; set; }
        public string? LogoEmpresaUrl { get; set; }
        public string? DescripcionCorporativa { get; set; }

        public List<Role.Role> Roles { get; set; } = new();
    }
}