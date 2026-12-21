using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.Infrastructure;

public static class DependencyInjection {
	public static IServiceCollection
	AddInfrastructure(this IServiceCollection services,
	                  IConfiguration          configuration) {
		var connectionString =
		    configuration.GetConnectionString("DefaultConnection")
		    ?? throw new Exception("Database connection "
		                           + "string is not found.");

		services.AddDbContext<SupportTicketDbContext>(
		    options => options.UseNpgsql(connectionString));

		return services;
	}
}
