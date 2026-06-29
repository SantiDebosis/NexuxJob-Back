using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Collections.Generic;
using System.Linq;

namespace NexusJob.Utils
{
    public class AuthOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var attributes = context.ApiDescription.CustomAttributes();
            bool isAuthorize = attributes.Any(attr => attr.GetType() == typeof(AuthorizeAttribute));
            bool isAllowAnonymous = attributes.Any(attr => attr.GetType() == typeof(AllowAnonymousAttribute));

            if (!isAuthorize || isAllowAnonymous) return;

            var securityScheme = new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Token" }
            };

            operation.Security = new List<OpenApiSecurityRequirement>
            {
                new OpenApiSecurityRequirement { [securityScheme] = System.Array.Empty<string>() }
            };
        }
    }
}
