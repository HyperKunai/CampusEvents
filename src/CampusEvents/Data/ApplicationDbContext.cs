using CampusEvents.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
	public const string SqlServerCategoryNameCollation = "SQL_Latin1_General_CP1_CI_AS";
	public const string SqliteCategoryNameCollation = "NOCASE";

	public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
		: base(options)
	{
	}

	public string EffectiveCategoryNameCollation =>
		Database.IsSqlite() ? SqliteCategoryNameCollation : SqlServerCategoryNameCollation;

	public DbSet<Category> Categories => Set<Category>();

	public DbSet<Event> Events => Set<Event>();

	public DbSet<Registration> Registrations => Set<Registration>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<Registration>(entity =>
		{
			entity.HasOne(registration => registration.User)
				.WithMany(user => user.Registrations)
				.HasForeignKey(registration => registration.UserId)
				.OnDelete(DeleteBehavior.Restrict);

			entity.HasOne(registration => registration.Event)
				.WithMany(eventItem => eventItem.Registrations)
				.HasForeignKey(registration => registration.EventId)
				.OnDelete(DeleteBehavior.Restrict);

			entity.HasIndex(registration => registration.EventId);
			entity.HasIndex(registration => new { registration.UserId, registration.EventId }).IsUnique();
		});

		modelBuilder.Entity<Category>(entity =>
		{
			var nameProperty = entity.Property(category => category.Name)
				.IsRequired()
				.HasMaxLength(100);

			if (Database.IsSqlite())
			{
				nameProperty.UseCollation(SqliteCategoryNameCollation);
			}
			else
			{
				nameProperty.UseCollation(SqlServerCategoryNameCollation);
			}

			entity.HasIndex(category => category.Name).IsUnique();
		});
	}
}