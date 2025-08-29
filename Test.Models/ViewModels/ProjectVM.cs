using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Test.Models.ViewModels
{
	public class ProjectVM
	{
		public Project Project { get; set; }
		[ValidateNever]
		public IEnumerable<SelectListItem> ManagerList { get; set; }
	}
}
