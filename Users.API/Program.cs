using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Users.Infrastructure.Extensions;
using Users.Application.Handlers;
using FluentValidation;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);


//  SERILOG

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();


//  CONTROLLERS

builder.Services.AddControllers();


//  SWAGGER

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Users API", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new()
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "JWT Authorization header"
    });

    options.AddSecurityRequirement(new()
    {
        {
            new()
            {
                Reference = new()
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});


//  MEDIATR (Solo Application Layer)

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetAllUsersQueryHandler).Assembly));


//  FLUENT VALIDATION

builder.Services.AddValidatorsFromAssembly(typeof(GetAllUsersQueryHandler).Assembly);


//  INFRASTRUCTURE (incluye Repositories)

builder.Services.AddInfrastructure(builder.Configuration);


//  NO MAPEAR CLAIMS AUTOMÁTICOS

JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
JwtSecurityTokenHandler.DefaultInboundClaimTypeMap["roles"] = "roles";


//  AUTENTICACIÓN JWT (KEYCLOAK)

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Keycloak:Authority"];
        options.RequireHttpsMetadata = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = false, 
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.Zero,

           
            RoleClaimType = "roles",
            NameClaimType = "preferred_username"
        };

        
        //  Extraer roles de realm_access.roles
        
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                var identity = context.Principal?.Identity as ClaimsIdentity;

                var realmAccess = context.Principal?.FindFirst("realm_access")?.Value;

                if (!string.IsNullOrEmpty(realmAccess))
                {
                    using var doc = JsonDocument.Parse(realmAccess);

                    if (doc.RootElement.TryGetProperty("roles", out var rolesElement))
                    {
                        foreach (var role in rolesElement.EnumerateArray())
                        {
                            var roleName = role.GetString();

                            if (!string.IsNullOrEmpty(roleName))
                            {
                                identity?.AddClaim(new Claim("roles", roleName));
                            }
                        }
                    }
                }

                var username = context.Principal?.FindFirst("preferred_username")?.Value;
                var roles = identity?.FindAll("roles").Select(r => r.Value);

                Console.WriteLine($" Users.API - Usuario autenticado: {username}");
                Console.WriteLine($" Roles detectados: {string.Join(", ", roles ?? [])}");

                return Task.CompletedTask;
            },
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($" Users.API - Auth Failed: {context.Exception.Message}");
                return Task.CompletedTask;
            }
        };
    });


//  AUTORIZACIÓN

builder.Services.AddAuthorization();


//  CORS

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});


//  BUILD

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();


//  ENDPOINTS

app.MapControllers();

app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    timestamp = DateTime.UtcNow
})).WithTags("Health");

Log.Information("🚀 Users API iniciada en puerto 5242");

app.Run();