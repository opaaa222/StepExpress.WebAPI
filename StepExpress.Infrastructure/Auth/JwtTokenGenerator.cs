using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using StepExpress.Domain.Interfaces;
using StepExpress.Domain.Models.Entities;
using System.Security.Claims;
using System.Text;

namespace StepExpress.Infrastructure.Auth
{
	public class JwtTokenGenerator : IJwtTokenGenerator
	{
		private readonly JwtSettings _settings;

		public JwtTokenGenerator(JwtSettings settings)
		{
			_settings = settings;
		}

		public string GenerateToken(User user)
		{
			var claims = new List<Claim>
			{
				new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
				new Claim(ClaimTypes.Email, user.Email),
				new Claim(ClaimTypes.Role, user.Role.ToString())
			};

			if (user.DriverId.HasValue)
			{
				claims.Add(new Claim("driverId", user.DriverId.Value.ToString()));
			}

			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));

			var descriptor = new SecurityTokenDescriptor
			{
				Subject = new ClaimsIdentity(claims),
				Issuer = _settings.Issuer,
				Audience = _settings.Audience,
				Expires = DateTime.UtcNow.AddMinutes(_settings.ExpiresInMinutes),
				SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
			};

			return new JsonWebTokenHandler().CreateToken(descriptor);
		}
	}
}
