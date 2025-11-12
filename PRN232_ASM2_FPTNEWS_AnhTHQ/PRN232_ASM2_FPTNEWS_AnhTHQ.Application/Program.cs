using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.ErrorReponse;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Application.Services.Interfaces;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Domain.Interfaces;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Infrastructure.Data;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Infrastructure.DAO;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Infrastructure.JWT;
using PRN232_ASM2_FPTNEWS_AnhTHQ.Infrastructure.Repositories;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

// Add OpenAPI/Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FuNews_SE182634_AnhTHQ API",
        Version = "v1",
        Description = "News Articles API "
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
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
                        new string[] {}
                    }
                });
});

// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JWT:Issuer"],
            ValidAudience = builder.Configuration["JWT:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecretKey"]))
        };

        options.Events = new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/json";

                var error = ErrorCodes.GetError(ErrorCodes.HB40101);
                var errorResponse = new ErrorResponse
                {
                    ErrorCode = ErrorCodes.HB40101,
                    Message = error.Message,
                    Details = "Authentication token is missing or invalid. Please login to get a valid token.",
                    Timestamp = DateTime.UtcNow
                };

                return context.Response.WriteAsJsonAsync(errorResponse);
            },
            OnForbidden = context =>
            {
                context.Response.StatusCode = 403;
                context.Response.ContentType = "application/json";

                var error = ErrorCodes.GetError(ErrorCodes.HB40301);
                var errorResponse = new ErrorResponse
                {
                    ErrorCode = ErrorCodes.HB40301,
                    Message = error.Message,
                    Details = "You do not have permission to access this resource.",
                    Timestamp = DateTime.UtcNow
                };

                return context.Response.WriteAsJsonAsync(errorResponse);
            },
            OnAuthenticationFailed = context =>
            {
                if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                {
                    context.Response.Headers.Add("Token-Expired", "true");
                }
                return Task.CompletedTask;
            }
        };
    });

// Authorization Policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));
    options.AddPolicy("RequireModeratorRole", policy => policy.RequireRole("Moderator"));
    options.AddPolicy("RequireDeveloperRole", policy => policy.RequireRole("Developer"));
    options.AddPolicy("RequireMemberRole", policy => policy.RequireRole("Member"));
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Database Context
builder.Services.AddDbContext<FPTNewsContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// DAOs
builder.Services.AddScoped<AuthDAO>();
builder.Services.AddScoped<CategoryDAO>();
builder.Services.AddScoped<NewsArticleDAO>();
builder.Services.AddScoped<UserDAO>();

// Repositories
builder.Services.AddScoped<IAuthRepos, AuthRepos>();
builder.Services.AddScoped<CategoryRepos>();
builder.Services.AddScoped<ICategoryRepos, CategoryRepos>();
builder.Services.AddScoped<NewsArticleRepos>();
builder.Services.AddScoped<INewsArticleRepos, NewsArticleRepos>();
builder.Services.AddScoped<UserRepos>();
builder.Services.AddScoped<IUserRepos, UserRepos>();

// Services
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<INewsArticleService, NewsArticleService>();
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";

        var error = ErrorCodes.GetError(ErrorCodes.HB50001);
        var contextFeature = context.Features.Get<IExceptionHandlerFeature>();

        var errorResponse = new ErrorResponse
        {
            ErrorCode = ErrorCodes.HB50001,
            Message = error.Message,
            Details = contextFeature?.Error?.Message ?? "An unexpected error occurred",
            Timestamp = DateTime.UtcNow
        };

        await context.Response.WriteAsJsonAsync(errorResponse);
    });
});

// Enable Swagger in all environments (or you can keep it only in Development)
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "FuNews Management API v1");
    options.RoutePrefix = "swagger"; // Swagger accessible at /swagger
    options.DocumentTitle = "FuNews API Documentation";
});

// CORS Setups
app.UseCors("AllowFrontend");

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
