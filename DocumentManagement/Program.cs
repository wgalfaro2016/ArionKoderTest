using DocumentManagement.Application;
using DocumentManagement.Application.Authentication;
using DocumentManagement.Application.Authentication.Handlers;
using DocumentManagement.Application.Authentication.Interfaces;
using DocumentManagement.Application.Common.Interfaces;
using DocumentManagement.Domain.Enums;
using DocumentManagement.Infrastructure;
using DocumentManagement.Infrastructure.Authentication;
using DocumentManagement.Infrastructure.Identity;
using DocumentManagement.Infrastructure.Repository;
using DocumentManagement.Infrastructure.Services;
using DocumentManagement.Infrastructure.Storage;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpContextAccessor();
// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DocumentManagementDB");
builder.Services.AddDbContext<MyDbContext>(opt => opt.UseSqlServer(connectionString));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddScoped<IDocumentStorageService, DocumentStorageService>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IDocumentAccessService, DocumentAccessService>();

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(LoginHandler).Assembly));

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()!;
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret));

builder.Services.AddSingleton<ITokenService, JwtTokenService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o => {
        o.RequireHttpsMetadata = false; 
        o.TokenValidationParameters = new() {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateLifetime = true
        };
    });

builder.Services.AddAuthorization(options => {
    options.AddPolicy(nameof(UserRole.Viewer),
        p => p.RequireRole(
            UserRole.Viewer.ToString(),
            UserRole.Contributor.ToString(),
            UserRole.Manager.ToString(),
            UserRole.Admin.ToString()));

    options.AddPolicy(nameof(UserRole.Contributor),
        p => p.RequireRole(
            UserRole.Contributor.ToString(),
            UserRole.Manager.ToString(),
            UserRole.Admin.ToString()));

    options.AddPolicy(nameof(UserRole.Manager),
        p => p.RequireRole(
            UserRole.Manager.ToString(),
            UserRole.Admin.ToString()));

    options.AddPolicy(nameof(UserRole.Admin),
        p => p.RequireRole(UserRole.Admin.ToString()));
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => {
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "DocumentManagement", Version = "v1" });

    // 🔒 Configurar autenticación JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme {
        Description = "JWT Authorization header usando el esquema Bearer. Ejemplo: 'Bearer {token}'",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
