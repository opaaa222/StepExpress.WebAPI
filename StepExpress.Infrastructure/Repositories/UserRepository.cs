using Microsoft.EntityFrameworkCore;
using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.Entities;
using StepExpress.Infrastructure.Data;

namespace StepExpress.Infrastructure.Repositories
{
	public class UserRepository : IUserRepository
	{
		private readonly StepExpressDbContext _context;

		public UserRepository(StepExpressDbContext context)
		{
			_context = context;
		}

		public async Task<ICollection<User>> GetAllUsersAsync()
		{
			return await _context.Users.ToListAsync();
		}

		public async Task<User?> GetUserByEmailAsync(string email)
		{
			return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
		}

		public async Task CreateUserAsync(User user)
		{
			await _context.Users.AddAsync(user);
		}
	}
}
