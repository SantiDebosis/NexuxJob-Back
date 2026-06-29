using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexusJob.Models.Muro
{
    public class Comentario
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int PublicacionId { get; set; }

        [Required]
        public string ContenidoTexto { get; set; } = null!;

        public int AutorId { get; set; }
        [ForeignKey("AutorId")]
        public User.User Autor { get; set; } = null!;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
