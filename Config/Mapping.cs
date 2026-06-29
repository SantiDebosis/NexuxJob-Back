using AutoMapper;
using System.Linq;
using NexusJob.Models.User;
using NexusJob.Models.User.Dto;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NexusJob.Config
{
    public class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<int?, int>().ConvertUsing((src, dest) => src ?? dest);
            CreateMap<bool?, bool>().ConvertUsing((src, dest) => src ?? dest);
            CreateMap<string?, string>().ConvertUsing((src, dest) => src ?? dest);

            CreateMap<RegisterDTO, User>();
            CreateMap<User, UserWithoutPassDTO>().ForMember(
                dest => dest.Roles,
                opt => opt.MapFrom(e => e.Roles.Select(x => x.Name).ToList())
            );
        }
    }
}
