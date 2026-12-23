using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.Entities;
using StepExpress.Domain.Models.Enums;

namespace StepExpress.Infrastructure.Data
{
    public static class DbSeeder
    {
        public static void SeedAdmin(
            StepExpressDbContext context,
            IPasswordHasher passwordHasher,
            string email,
            string password)
        {
            if (context.Users.Any(u => u.Role == UserRole.Admin))
            {
                return;
            }

            context.Users.Add(new User
            {
                Email = email.Trim().ToLowerInvariant(),
                PasswordHash = passwordHasher.Hash(password),
                Role = UserRole.Admin,
                IsActive = true
            });
            context.SaveChanges();
        }
    }
}