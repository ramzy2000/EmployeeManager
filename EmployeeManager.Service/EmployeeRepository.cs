using EmployeeManager.Service.Database;
using EmployeeManager.Service.Models;

namespace EmployeeManager.Service
{
	public class EmployeeRepository : IEmployeeRepository
	{
		private readonly AppDBContext _context;

		public EmployeeRepository(AppDBContext context)
		{
			context = _context ?? throw new ArgumentNullException(nameof(context));
		}

		public async Task<int> AddAsync(Employee employee)
		{
			if(employee == null)
			{
				throw new ArgumentNullException(nameof(employee));
			}

			try
			{
				_context.Employees.Add(employee);
				await _context.SaveChangesAsync();
				return employee.Id;
			}
			catch(DbUpdateException ex)
			{
				throw new Exception("Failed to add employee", ex);
			}
		}
	}
}
