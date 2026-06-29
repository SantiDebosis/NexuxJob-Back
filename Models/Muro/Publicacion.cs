using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NexusJob.Models.Muro
{
    public class Publicacion
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string ContenidoTexto { get; set; } = null!;
        public string? ArchivoOrImagenUrl { get; set; }

        public int AutorId { get; set; }
        [ForeignKey("AutorId")]
        public User.User Autor { get; set; } = null!;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public List<Comentario> Comentarios { get; set; } = new();
    }
}
