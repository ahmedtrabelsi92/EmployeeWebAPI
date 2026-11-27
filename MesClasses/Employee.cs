using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace MesClasses
{
	public class Employee
	{
		public int EmployeeId { get; set; }

		[Required, StringLength(100, MinimumLength = 2)]
		public string FirstName { get; set; } = null!;

		[Required]
		public string LastName { get; set; } = null!;

		[Required, EmailAddress]
		public string Email { get; set; } = null!;

		public DateTime DateOfBrith { get; set; }
		public Gender Gender { get; set; }
		public int DepartmentId { get; set; }
		public string? PhotoPath { get; set; }
		public Department? Department { get; set; }
	}
}