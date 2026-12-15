using StepExpress.Domain.Models.Entities;

namespace StepExpress.Domain.Interfaces
{
	public interface IJwtTokenGenerator
	{
		string GenerateToken(User user);
	}
}
