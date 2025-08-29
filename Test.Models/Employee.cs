using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Test.Models
{
	public class Employee
	{
		[Key]
		public int Id { get; set; }
		[Required]
		[MaxLength(30)]
		[DisplayName("First Name")]
		public string FirstName { get; set; }
		[Required]
		[MaxLength(30)]
		[DisplayName("Last Name")]
		public string LastName { get; set; }
		[MaxLength(30)]
		[DisplayName("Middle Name")]
		public string MiddleName { get; set; }
		[Required]
		[MaxLength(30)]
		[DisplayName("Email")]
		public string Email { get; set; }
	}
}
