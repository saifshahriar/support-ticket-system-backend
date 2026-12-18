using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Infrastructure.Persistence;

public class SupportTicketDbContext(
    DbContextOptions<SupportTicketDbContext> options) : DbContext
(options) {
	public DbSet<User> Users { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder) {
		base.OnModelCreating(modelBuilder);
		modelBuilder.ApplyConfigurationsFromAssembly(
		    typeof(SupportTicketDbContext).Assembly);
	}
}
