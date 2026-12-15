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
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authorization;
using StepExpress.Infrastructure.Repositories;

namespace StepExpress.WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            
            builder.Services.AddControllers()
                .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

          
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

            builder.Services.AddDbContext<StepExpressDbContext>(options =>
            {
                options.UseSqlServer
                (builder.Configuration
                .GetConnectionString("DefaultConnection"));
            });

       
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

            builder.Services.AddSingleton(jwtSettings);
            builder.Services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
            builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

            
            builder.Services.AddAutoMapper(cf =>
            {
                cf.AddProfile<DriverProfile>();
                cf.AddProfile<TruckProfile>();
                cf.AddProfile<RouteProfile>();
                cf.AddProfile<UserProfile>();
            });

           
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
                });

            builder.Services.AddAuthorization();

            

            var app = builder.Build();

            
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

            app.Run();
        }
    }
}
