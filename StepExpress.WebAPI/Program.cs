using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using StepExpress.Application.Profiles;
using StepExpress.Application.Services.Implementatons;
using StepExpress.Application.Services.Interfaces;
using StepExpress.Domain.Interfaces;
using StepExpress.Infrastructure;
using StepExpress.Infrastructure.Auth;
using StepExpress.Infrastructure.Data;
using StepExpress.Infrastructure.Repositories;
using System.Text;
using System.Text.Json.Serialization;

namespace StepExpress.WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // Enums are shown as text ("Admin") in JSON and Swagger
            builder.Services.AddControllers()
                .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            ///////////////////// swagger (with "Authorize" button for JWT)
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Paste only the token here (without the word 'Bearer')"
                });

                c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
            });

            //////////////////// context
            builder.Services.AddDbContext<StepExpressDbContext>(options =>
            {
                options.UseSqlServer
                (builder.Configuration
                .GetConnectionString("DefaultConnection"));
            });

            //////////////////// repositories
            builder.Services.AddScoped<IDriverRepository, DriverRepository>();
            builder.Services.AddScoped<ITruckRepository, TruckRepository>();
            builder.Services.AddScoped<IRouteRepository, RouteRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();

            //////////////////// services
            builder.Services.AddScoped<IDriverService, DriverService>();
            builder.Services.AddScoped<ITruckService, TruckService>();
            builder.Services.AddScoped<IRouteService, RouteService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IAuthService, AuthService>();

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            //////////////////// auth helpers
            var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()
                ?? throw new InvalidOperationException("Jwt section is missing in appsettings");

            // The key is a secret: it lives in user-secrets (development) or in an environment variable (production)
            if (jwtSettings.Key.Length < 32)
            {
                throw new InvalidOperationException(
                    "Jwt:Key is missing or shorter than 32 characters. " +
                    "Set it with: dotnet user-secrets set \"Jwt:Key\" \"<long random text>\" --project StepExpress.WebAPI");
            }

            //if (jwtSettings.Key.Length < 32)
            //{
            //    throw new InvalidOperationException("Jwt:Key is missing or too short");
            //}
            builder.Services.AddSingleton(jwtSettings);
            builder.Services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
            builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

            //////////////////// automapper
            builder.Services.AddAutoMapper(cf =>
            {
                cf.AddProfile<DriverProfile>();
                cf.AddProfile<TruckProfile>();
                cf.AddProfile<RouteProfile>();
                cf.AddProfile<UserProfile>();
            });

            //////////////////// jwt authentication
            builder.Services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSettings.Issuer,
                        ValidAudience = jwtSettings.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtSettings.Key))
                    };

                   
                    options.Events = new JwtBearerEvents
                    {
                        OnTokenValidated = async context =>
                        {
                            var claim = context.Principal?.FindFirst("driverId")?.Value;
                            if (int.TryParse(claim, out var driverId))
                            {
                                var db = context.HttpContext.RequestServices
                                    .GetRequiredService<StepExpressDbContext>();

                                var isActive = await db.Drivers
                                    .AnyAsync(d => d.Id == driverId && d.IsActive);

                                if (!isActive)
                                {
                                    context.Fail("Driver is inactive");
                                }
                            }
                        }
                    };
                });

            builder.Services.AddAuthorization();

            //////////////////

            var app = builder.Build();

            // Create the first Admin if there are no users yet
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<StepExpressDbContext>();
                var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

                var adminEmail = builder.Configuration["AdminSeed:Email"];
                var adminPassword = builder.Configuration["AdminSeed:Password"];

                if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
                {
                    DbSeeder.SeedAdmin(context, passwordHasher, adminEmail, adminPassword);
                }
            }

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseDefaultFiles();   
            app.UseStaticFiles();   

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.MapFallbackToFile("index.html");

            app.Run();
        }
    }
}