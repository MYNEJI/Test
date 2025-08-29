using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
using Test.Models;
using TestWeb.DataAccess.Repository.IRepository;

namespace TestWeb.Controllers
{
	/// <summary>
	/// Controller to manage Home entities.
	/// </summary>
	public class HomeController : Controller
	{
		private readonly ILogger<HomeController> _logger;
		private readonly IUnitOfWork _unitOfWork;

		public HomeController(ILogger<HomeController> logger, IUnitOfWork unitOfWork)
		{
			_logger = logger;
			_unitOfWork = unitOfWork;
		}

		public IActionResult Index()
		{

			var projectList = _unitOfWork.Project.GetAll(includeProperties: "Manager");
			return View(projectList);
		}

		public IActionResult Details(int projectId)
		{
			if (projectId == 0)
			{
				return NotFound();
			}

			var project = _unitOfWork.Project.Get(
				u => u.Id == projectId,
				includeProperties: "Manager,ProjectDocuments,ProjectEmployees.Employee"
			);

			if (project == null)
			{
				return NotFound();
			}

			return View(project);
		}
	}
}
