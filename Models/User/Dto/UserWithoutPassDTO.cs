using System.Collections.Generic;

namespace NexusJob.Models.User.Dto
{
    public class UserWithoutPassDTO
    {
        public int Id { get; set; }
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Apellido { get; set; }
        public string? Especialidad { get; set; }
        public string? NombreEmpresa { get; set; }
        public List<string> Roles { get; set; } = new();
    }
}
