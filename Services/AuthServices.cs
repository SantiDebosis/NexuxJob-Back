using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using NexusJob.Models.User;
using NexusJob.Models.User.Dto;
using NexusJob.Utils;

namespace NexusJob.Services
{
    public class AuthServices
    {
        private readonly UserServices _userServices;
        private readonly IEncoderServices _encoderServices;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        internal readonly string _secret;

        public AuthServices(UserServices userServices, IEncoderServices encoderServices, IConfiguration config, IMapper mapper)
        {
            _userServices = userServices;
            _encoderServices = encoderServices;
            _config = config;
            _secret = _config.GetSection("Secrets:JWT")?.Value?.ToString() ?? "ClaveSecretaSuperSeguraDeNexusJob2026!";
            _mapper = mapper;
        }

        public async Task<UserWithoutPassDTO> Register(RegisterDTO register)
        {
            var user = await _userServices.GetOneByEmailOrUsername(register.Email, register.UserName);
            if (user != null)
            {
                throw new HttpResponseError(HttpStatusCode.BadRequest, "User already exists");
            }
            return await _userServices.CreateOne(register);
        }

        public async Task<LoginResponseDTO> Login(LoginDTO login, HttpContext context)
        {
            string datum = login.EmailOrUsername;
            var user = await _userServices.GetOneByEmailOrUsername(datum, datum);

            if (user == null || !_encoderServices.Verify(login.Password, user.Password))
            {
                throw new HttpResponseError(HttpStatusCode.BadRequest, "Invalid credentials");
            }

            await SetCookie(user, context);
            string token = GenerateJwt(user);

            return new LoginResponseDTO
            {
                Token = token,
                User = _mapper.Map<UserWithoutPassDTO>(user)
            };
        }

        public async Task Logout(HttpContext context)
        {
            await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        private async Task SetCookie(User user, HttpContext context)
        {
            var claims = new List<Claim> { new Claim("id", user.Id.ToString()) };
            foreach (var role in user.Roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.Name));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTime.UtcNow.AddDays(1) });
        }

        private string GenerateJwt(User user)
        {
            var key = Encoding.UTF8.GetBytes(_secret);
            var claims = new ClaimsIdentity();
            claims.AddClaim(new Claim("id", user.Id.ToString()));

            foreach (var role in user.Roles)
            {
                claims.AddClaim(new Claim(ClaimTypes.Role, role.Name));
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = claims,
                Expires = DateTime.UtcNow.AddDays(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
        }
    }
}