using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.Linq;
using System.Text;
using NexusJob.Config;
using NexusJob.Repositories;
using NexusJob.Services;
using NexusJob.Utils;

var builder = WebApplication.CreateBuilder(args);

// Inyección de Controladores
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => {
    options.SwaggerDoc("v1", new OpenApiInfo { Version = "v1", Title = "NexusJob API" });
    options.AddSecurityDefinition("Token", new OpenApiSecurityScheme
    {
        BearerFormat = "JWT",
        Description = "JWT Authorization con esquema Bearer.",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Name = "Authorization",
        Scheme = "bearer"
    });
    options.OperationFilter<AuthOperationFilter>();
});

// Registro de Interfaces y Servicios (Abstracción Total en Capa de Negocio)
builder.Services.AddScoped<IEncoderServices, EncoderServices>();
builder.Services.AddScoped<IEmpleoService, EmpleoService>();
builder.Services.AddScoped<IMuroService, MuroService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<UserServices>();
builder.Services.AddScoped<AuthServices>();

// Registro de Capas de Repositorios para Abstracción Total
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IVacanteRepository, VacanteRepository>();
builder.Services.AddScoped<IPostulacionRepository, PostulacionRepository>();
builder.Services.AddScoped<IMuroRepository, MuroRepository>();
builder.Services.AddScoped<IComentarioRepository, ComentarioRepository>();

// Configuración de AutoMapper
builder.Services.AddAutoMapper(opts => { }, typeof(Mapping));

// DB Context apuntado a tu cadena de conexión predeterminada
builder.Services.AddDbContext<ApplicationDbContext>(opts =>
{
    opts.UseSqlServer(builder.Configuration.GetConnectionString("authConnection"));
});

// Configuración de JWT tokens y cookies seguras
var secret = builder.Configuration.GetSection("Secrets:JWT")?.Value?.ToString() ?? "ClaveSecretaSuperSeguraDeNexusJob2026!";
var key = Encoding.UTF8.GetBytes(secret);

builder.Services.AddAuthentication(opts =>
{
    opts.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    opts.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    opts.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddJwtBearer(opts =>
{
    opts.SaveToken = true;
    opts.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true
    };
})
.AddCookie(opts =>
{
    opts.Cookie.HttpOnly = true;
    opts.Cookie.SameSite = SameSiteMode.None;
    opts.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    opts.ExpireTimeSpan = TimeSpan.FromDays(1);
});

var app = builder.Build();

// Configuración CORS para desarrollo local
app.UseCors(opts =>
{
    opts.AllowAnyMethod();
    opts.AllowAnyHeader();
    opts.AllowCredentials();
    opts.WithOrigins("http://localhost:5173", "http://localhost:4173");
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Data Seeding de Roles Obligatorios antes del Run (Previene errores de consistencia en cascada)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Asegura la base de datos creada sin interferir con tus migraciones manuales posteriores
    context.Database.EnsureCreated();

    if (!context.Roles.Any())
    {
        context.Roles.AddRange(
            new NexusJob.Models.Role.Role { Name = NexusJob.Enums.ROLE.CANDIDATO },
            new NexusJob.Models.Role.Role { Name = NexusJob.Enums.ROLE.EMPRESA },
            new NexusJob.Models.Role.Role { Name = NexusJob.Enums.ROLE.ADMIN }
        );
        context.SaveChanges();
    }
}

app.Run();