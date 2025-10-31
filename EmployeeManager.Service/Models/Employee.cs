using System.ComponentModel.DataAnnotations;

namespace EmployeeManager.Service.Models
{
	public class Employee
	{
		[Key]
		public int Id {set; get;}
		[Required]
		public string Name {set; get;}
		public string Role {set; get;}
		public DateTime HireDate {set; get;} = DateTime.Now;
	}
}
