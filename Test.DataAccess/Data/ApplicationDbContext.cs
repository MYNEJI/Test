using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using Test.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace TestWeb.DataAccess.Data
{
	/// <summary>
	/// Application database context that defines the DbSets (tables) 
	/// and configurations for Entity Framework Core.
	/// Inherits from DbContext and is used to query and save data.
	/// </summary>
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
		{
		}
		// DbSet represents a collection (table) of entities in the database
		public DbSet<Employee> Employees { get; set; }
		public DbSet<Project> Projects { get; set; }
		public DbSet<ProjectDocument> ProjectDocuments { get; set; }
		public DbSet<ProjectEmployee> ProjectEmployees { get; set; }

		/// <summary>
		/// This method is used to configure the model (entity relationships, constraints, etc.)
		/// </summary>
		/// <param name="modelBuilder"></param>
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{

			base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<Employee>().HasData(
				new Employee
				{
					Id = 1,
					FirstName = "Ivan",
					LastName = "Ivanov",
					MiddleName = "Ivanovich",
					Email = "ivan.ivanov@example.com"
				},
				new Employee
				{
					Id = 2,
					FirstName = "Petr",
					LastName = "Petrov",
					MiddleName = "Petrovich",
					Email = "petr.petrov@example.com"
				},
				new Employee
				{
					Id = 3,
					FirstName = "Svetlana",
					LastName = "Sidorova",
					MiddleName = "Sidorovna",
					Email = "svetlana.sidorova@example.com"
				}
			);

			modelBuilder.Entity<Project>().HasData(
				new Project
				{
					Id = 1,
					Name = "CRM Development",
					CustomerCompany = "Customer Ltd.",
					ExecutorCompany = "IT Solutions Inc.",
					StartDate = new DateTime(2025, 1, 15),
					EndDate = new DateTime(2025, 6, 30),
					Priority = 5,
					ManagerId = 1
				},
				new Project
				{
					Id = 2,
					Name = "Mobile Banking App",
					CustomerCompany = "BankCorp",
					ExecutorCompany = "FinTech Group",
					StartDate = new DateTime(2025, 2, 1),
					EndDate = new DateTime(2025, 12, 31),
					Priority = 4,
					ManagerId = 2
				},
				new Project
				{
					Id = 3,
					Name = "Website Redesign",
					CustomerCompany = "RetailMarket",
					ExecutorCompany = "WebStudio Agency",
					StartDate = new DateTime(2025, 3, 10),
					EndDate = new DateTime(2025, 7, 20),
					Priority = 3,
					ManagerId = 3
				}
			);

			modelBuilder.Entity<ProjectEmployee>()
			   .HasOne(pe => pe.Project)
			   .WithMany(p => p.ProjectEmployees)
			   .HasForeignKey(pe => pe.ProjectId)
			   .OnDelete(DeleteBehavior.Restrict);
		}
	}
}