using System.Text;
using System.Threading.RateLimiting;
using Anthropic;
using Examen.Api.Extensions;
using Examen.Api.Seeders;
using Microsoft.OpenApi.Models;
using Anthropic.Core;
using Examen.Data.Repositories.Implementations;
using Examen.Data.Repositories.Interfaces;
using Examen.Models.Entities;
using Examen.Services.Implementations;
using Examen.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var connectionString =
    builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException(
        "Connection string not configured.");

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient", policy =>
    {
        policy.WithOrigins("https://localhost:5002")
              .WithMethods("GET", "POST", "PUT", "DELETE")
              .AllowAnyHeader()
              .AllowCredentials();
    });
});


// JWT
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));

var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()
    ?? throw new InvalidOperationException("JWT settings not configured.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window      = TimeSpan.FromMinutes(1),
                QueueLimit  = 0
            }));
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

// Anthropic
builder.Services.Configure<AnthropicSettings>(
    builder.Configuration.GetSection("Anthropic"));

builder.Services.AddSingleton<IAnthropicClient>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<AnthropicSettings>>().Value;
    return new AnthropicClient(new ClientOptions { ApiKey = settings.ApiKey });
});
builder.Services.AddScoped<ICompetencyRepository>(_ =>
    new CompetencyRepository(connectionString));
builder.Services.AddScoped<IQuestionRepository>(_ =>
    new QuestionRepository(connectionString));
builder.Services.AddScoped<IExamRepository>(_ =>
    new ExamRepository(connectionString));
builder.Services.AddScoped<IUserRepository>(_ =>
    new UserRepository(connectionString));
builder.Services.AddScoped<IResultRepository>(_ =>
    new ResultRepository(connectionString));
builder.Services.AddScoped<IAuthRepository>(_ =>
    new AuthRepository(connectionString));
builder.Services.AddScoped<IAdminRepository>(_ =>
    new AdminRepository(connectionString));
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IQuestionGeneratorService, QuestionGeneratorService>();
builder.Services.AddScoped<IExamService, ExamService>();
builder.Services.AddScoped<IResultService, ResultService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name         = "Authorization",
        Type         = SecuritySchemeType.Http,
        Scheme       = "bearer",
        BearerFormat = "JWT",
        In           = ParameterLocation.Header,
        Description  = "Ingresa el access token JWT (sin el prefijo 'Bearer')"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id   = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseGlobalExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowBlazorClient");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await AdminSeeder.SeedAsync(app.Services, app.Configuration);

app.Run();
