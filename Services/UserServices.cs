using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using NexusJob.Config;
using NexusJob.Enums;
using NexusJob.Models.User;
using NexusJob.Models.User.Dto;
using NexusJob.Repositories;
using NexusJob.Utils;

namespace NexusJob.Services
{
    public class UserServices
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;
        private readonly IEncoderServices _encoderServices;
        private readonly ApplicationDbContext _db;

        public UserServices(IUserRepository repo, IMapper mapper, IEncoderServices encoderServices, ApplicationDbContext db)
        {
            _repo = repo;
            _mapper = mapper;
            _encoderServices = encoderServices;
            _db = db;
        }

        public async Task<List<UserWithoutPassDTO>> GetAll()
        {
            var users = await _repo.GetAllAsync();
            return _mapper.Map<List<UserWithoutPassDTO>>(users);
        }

        public async Task<User> GetOneByEmailOrUsername(string? email, string? username)
        {
            if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(email))
            {
                throw new HttpResponseError(HttpStatusCode.BadRequest, "Email and Username are empty");
            }
            return await _repo.GetOneAsync(x => x.Email == email || x.UserName == username);
        }

        public async Task<UserWithoutPassDTO> CreateOne(RegisterDTO register)
        {
            var user = _mapper.Map<User>(register);
            user.Password = _encoderServices.Encode(user.Password);

            string rolAsignar = (register.RolSeleccionado == ROLE.EMPRESA) ? ROLE.EMPRESA : ROLE.CANDIDATO;

            var role = await _db.Roles.FirstOrDefaultAsync(r => r.Name == rolAsignar);
            if (role == null)
            {
                role = new Models.Role.Role { Name = rolAsignar };
                _db.Roles.Add(role);
                await _db.SaveChangesAsync();
            }

            user.Roles = new() { role };
            await _repo.CreateOneAsync(user);

            return _mapper.Map<UserWithoutPassDTO>(user);
        }
    }
}