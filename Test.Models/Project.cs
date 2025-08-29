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
	public class Project
	{
		[Key]
		public int Id { get; set; }
		[Required]
		public string Name { get; set; }
		[Required]
		public string CustomerCompany { get; set; }
		[Required]
		public string ExecutorCompany { get; set; }
		[Required]
		public DateTime StartDate { get; set; }
		[Required]
		public DateTime EndDate { get; set; }
		[Required]
		[Range(1, 5)]
		public int Priority { get; set; }
		public int ManagerId { get; set; }
		[ForeignKey("ManagerId")]
		[ValidateNever]
		public Employee Manager { get; set; }
		[ValidateNever]
		public List<ProjectDocument> ProjectDocuments { get; set; }
		[ValidateNever]
		public List<ProjectEmployee> ProjectEmployees { get; set; } = new();
	}
}