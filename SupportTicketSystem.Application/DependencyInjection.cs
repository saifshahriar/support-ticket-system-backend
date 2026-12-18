using Microsoft.Extensions.DependencyInjection;

namespace SupportTicketSystem.Application;

public static class DependencyInjection {
	public static IServiceCollection
	AddApplication(this IServiceCollection services) {
		// Scoped, because the services consume repositories that are scoped
		// alongside the EF Core DbContext.
		return services;
	}
}
