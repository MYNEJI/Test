using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Models
{
	public class ProjectDocument
	{
		public int Id { get; set; }
		[Required]
		public string DocumentUrl { get; set; }
		[Required]
		public string FileName { get; set; }
		public int ProjectId { get; set; }
		[ForeignKey("ProjectId")]
		public Project Project { get; set; }
	}
}
