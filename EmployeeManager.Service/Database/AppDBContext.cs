using Microsoft.EntityFrameworkCore;
using EmployeeManager.Service.Models;

namespace EmployeeManager.Service.Database
{
	public class AppDBContext : DbContext
	{
		public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
   		{
			
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Employee>().HasKey(e => e.Id);
			modelBuilder.Entity<Employee>().Property(e => e.Name).IsRequired();

			// Optional seeding (Task 5)
			modelBuilder.Entity<Employee>.HasData(
					new Employee {Id = 1, Name = "Casey", Role="Developer", Salary = 50000 }
			);
		}
	}
}
