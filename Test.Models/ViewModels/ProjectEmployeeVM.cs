using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Models.ViewModels
{
	public class ProjectEmployeeVM
	{
		public Project Project { get; set; }

		public IEnumerable<SelectListItem> EmployeeList { get; set; }

		public List<int> AssignedEmployees { get; set; }
		public int SelectedEmployeeId { get; set; }
	}
}
