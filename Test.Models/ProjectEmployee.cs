using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Models
{
	public class ProjectEmployee
	{
		[Key]
		public int Id { get; set; }
		public int EmployeeId { get; set; }
		[ForeignKey("EmployeeId")]
		[ValidateNever]
		public Employee Employee { get; set; }
		[Required]
		public int ProjectId { get; set; }
		[ForeignKey("ProjectId")]
		[ValidateNever]
		public Project Project { get; set; }
	}
}
