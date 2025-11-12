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
using Microsoft.AspNetCore.Mvc;                 
using Microsoft.AspNetCore.RateLimiting;       
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();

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
        p => p.RequireRole(UserRole.Viewer.ToString(), UserRole.Contributor.ToString(), UserRole.Manager.ToString(), UserRole.Admin.ToString()));
    options.AddPolicy(nameof(UserRole.Contributor),
        p => p.RequireRole(UserRole.Contributor.ToString(), UserRole.Manager.ToString(), UserRole.Admin.ToString()));
    options.AddPolicy(nameof(UserRole.Manager),
        p => p.RequireRole(UserRole.Manager.ToString(), UserRole.Admin.ToString()));
    options.AddPolicy(nameof(UserRole.Admin),
        p => p.RequireRole(UserRole.Admin.ToString()));
});


builder.Services.AddControllers()
    .AddJsonOptions(o => {
        o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => {
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "DocumentManagement", Version = "v1" });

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
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddApiVersioning(o => {
    o.ReportApiVersions = true;
    o.AssumeDefaultVersionWhenUnspecified = true;
    o.DefaultApiVersion = new ApiVersion(1, 0);
});
builder.Services.AddVersionedApiExplorer(o => {
    o.GroupNameFormat = "'v'VVV";
    o.SubstituteApiVersionInUrl = true;
});

builder.Services.AddProblemDetails();

builder.Services.AddRateLimiter(options => {
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("PerUserPolicy", httpContext => {
        var key =
            httpContext.User?.Identity?.IsAuthenticated == true
                ? (httpContext.User.Identity!.Name ??
                   httpContext.User.FindFirst("sub")?.Value ??
                   httpContext.Connection.RemoteIpAddress?.ToString() ??
                   "anon")
                : (httpContext.Connection.RemoteIpAddress?.ToString() ?? "anon");

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: key,
            factory: _ => new FixedWindowRateLimiterOptions {
                PermitLimit = 100,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
    });
});

const string CorsPolicyName = "FrontendDev";
builder.Services.AddCors(options => {
    options.AddPolicy(name: CorsPolicyName, policy => {
        policy.WithOrigins(
                "http://localhost:5173",   
                "https://localhost:5173"   
            )
            .AllowAnyHeader()
            .AllowAnyMethod()

            ;
    });
});


var app = builder.Build();


app.UseExceptionHandler(errApp => {
    errApp.Run(async ctx => {
        ctx.Response.ContentType = "application/problem+json";
        var problem = Results.Problem(
            title: "An unexpected error occurred while processing the request.",
            statusCode: StatusCodes.Status500InternalServerError);
        await problem.ExecuteAsync(ctx);
    });
});


app.UseStatusCodePages();


if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI(c => {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "DocumentManagement API v1");
        c.DefaultModelsExpandDepth(-1);
    });
}

app.UseHttpsRedirection();
app.UseHsts();
app.UseCors(CorsPolicyName);
app.UseRateLimiter();     

app.UseAuthentication();
app.UseAuthorization();
app.MapFallbackToFile("index.html");
app.MapControllers().RequireRateLimiting("PerUserPolicy");

app.Run();
