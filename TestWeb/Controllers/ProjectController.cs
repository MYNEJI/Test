using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Test.Models;
using Test.Models.ViewModels;
using TestWeb.DataAccess.Data;
using TestWeb.DataAccess.Repository.IRepository;

namespace TestWeb.Controllers
{
	/// <summary>
	/// Controller to manage Project entities.
	/// </summary>
	public class ProjectController : Controller
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IWebHostEnvironment _webHostEnvironment;
		public ProjectController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
		{
			_unitOfWork = unitOfWork;
			_webHostEnvironment = webHostEnvironment;
		}
		public IActionResult Index()
		{
			var objProjectList = _unitOfWork.Project.GetAll(includeProperties: "Manager").ToList();

			return View(objProjectList);
		}

		public IActionResult Upsert(int? id)
		{
			ProjectVM projectVM = new()
			{
				ManagerList = _unitOfWork.Employee.GetAll().Select(u => new SelectListItem
				{
					Text = u.FirstName + " " + u.LastName,
					Value = u.Id.ToString()
				}),
				Project = new Project()
			};
			if (id == null || id == 0)
			{
				//create
				return View(projectVM);
			}
			else
			{
				//update
				projectVM.Project = _unitOfWork.Project.Get(u => u.Id == id, includeProperties: "ProjectDocuments");
				return View(projectVM);
			}

		}
		[HttpPost]
		public IActionResult Upsert(ProjectVM projectVM, List<IFormFile> files)
		{
			if (ModelState.IsValid)
			{
				if (projectVM.Project.Id == 0)
				{
					_unitOfWork.Project.Add(projectVM.Project);
				}
				else
				{
					_unitOfWork.Project.Update(projectVM.Project);
				}

				_unitOfWork.Save();

				string wwwRootPath = _webHostEnvironment.WebRootPath;
				if (files != null)
				{

					foreach (IFormFile file in files)
					{
						// генерируем уникальное имя для хранения файла
						string storedFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

						// оригинальное имя (с которым пользователь загрузил)
						string originalFileName = Path.GetFileName(file.FileName);

						string projectPath = @"documents\projects\project-" + projectVM.Project.Id;
						string finalPath = Path.Combine(wwwRootPath, projectPath);

						if (!Directory.Exists(finalPath))
							Directory.CreateDirectory(finalPath);

						using (var fileStream = new FileStream(Path.Combine(finalPath, storedFileName), FileMode.Create))
						{
							file.CopyTo(fileStream);
						}

						ProjectDocument projectDocument = new()
						{
							DocumentUrl = @"\" + projectPath + @"\" + storedFileName, // путь для доступа
							FileName = originalFileName, // сохраняем читаемое название
							ProjectId = projectVM.Project.Id,
						};

						if (projectVM.Project.ProjectDocuments == null)
							projectVM.Project.ProjectDocuments = new List<ProjectDocument>();

						projectVM.Project.ProjectDocuments.Add(projectDocument);
						_unitOfWork.ProjectDocument.Add(projectDocument);
					}

					_unitOfWork.Project.Update(projectVM.Project);
					_unitOfWork.Save();
				}
				TempData["success"] = "Project created/updated successfully";
				return RedirectToAction("Index");
			}
			else
			{
				projectVM.ManagerList = _unitOfWork.Employee.GetAll().Select(u => new SelectListItem
				{
					Text = u.FirstName,
					Value = u.Id.ToString()
				});
				return View(projectVM);
			}
		}

		public IActionResult DeleteDocument(int documentId)
		{
			var documentToBeDeleted = _unitOfWork.ProjectDocument.Get(u => u.Id == documentId);
			int projectId = documentToBeDeleted.ProjectId;
			if (documentToBeDeleted != null)
			{
				if (!string.IsNullOrEmpty(documentToBeDeleted.DocumentUrl))
				{
					var oldDocumentPath =
								   Path.Combine(_webHostEnvironment.WebRootPath,
								   documentToBeDeleted.DocumentUrl.TrimStart('\\'));

					if (System.IO.File.Exists(oldDocumentPath))
					{
						System.IO.File.Delete(oldDocumentPath);
					}
				}

				_unitOfWork.ProjectDocument.Remove(documentToBeDeleted);
				_unitOfWork.Save();

				TempData["success"] = "Deleted successfully";
			}

			return RedirectToAction(nameof(Upsert), new { id = projectId });
		}

		public IActionResult AssignEmployee(int projectId)
		{
			var project = _unitOfWork.Project.Get(p => p.Id == projectId);

			if (project == null)
			{
				return NotFound();
			}

			var employees = _unitOfWork.Employee.GetAll().ToList();

			ProjectEmployeeVM vm = new ProjectEmployeeVM
			{
				Project = project,
				EmployeeList = employees.Select(e => new SelectListItem
				{
					Text = e.FirstName + " " + e.LastName,
					Value = e.Id.ToString()
				}).ToList(),
				AssignedEmployees = _unitOfWork.ProjectEmployee.GetAll(u => u.ProjectId == projectId)
								  .Select(u => u.EmployeeId).ToList()
			};
			return View(vm);
		}

		[HttpPost]
		public IActionResult AssignEmployee(ProjectEmployeeVM vm)
		{
			vm.EmployeeList = _unitOfWork.Employee.GetAll().Select(e => new SelectListItem
			{
				Text = e.FirstName + " " + e.LastName,
				Value = e.Id.ToString()
			}).ToList();

			vm.AssignedEmployees = _unitOfWork.ProjectEmployee.GetAll(u => u.ProjectId == vm.Project.Id)
									 .Select(u => u.EmployeeId)
									 .ToList();

			// Логика назначения
			var existingAssignment = _unitOfWork.ProjectEmployee.GetAll(u =>
				u.ProjectId == vm.Project.Id && u.EmployeeId == vm.SelectedEmployeeId).FirstOrDefault();

			if (existingAssignment == null)
			{
				_unitOfWork.ProjectEmployee.Add(new ProjectEmployee
				{
					ProjectId = vm.Project.Id,
					EmployeeId = vm.SelectedEmployeeId
				});
				var projectEmployee = _unitOfWork.Project.Get(u => u.Id == vm.Project.Id);

				_unitOfWork.Save();
				TempData["success"] = "Employee assigned successfully!";
			}
			else
			{
				TempData["error"] = "This employee is already assigned to this project.";
			}

			return RedirectToAction(nameof(AssignEmployee), new { projectId = vm.Project.Id });
		}

		[HttpPost]
		public IActionResult RemoveEmployee(int projectId, int employeeId)
		{
			var assignment = _unitOfWork.ProjectEmployee.GetAll(u =>
				u.ProjectId == projectId && u.EmployeeId == employeeId).FirstOrDefault();

			if (assignment != null)
			{
				_unitOfWork.ProjectEmployee.Remove(assignment);
				_unitOfWork.Save();
				TempData["success"] = "Employee removed successfully!";
			}
			else
			{
				TempData["error"] = "This employee is not assigned to this subject.";
			}

			return RedirectToAction(nameof(AssignEmployee), new { projectId });
		}


		#region API CALLS

		[HttpGet]
		public IActionResult GetAll()
		{
			var objProjectList = _unitOfWork.Project.GetAll(includeProperties: "Manager").ToList();
			return Json(new { data = objProjectList });
		}

		[HttpDelete]
		public IActionResult Delete(int? id)
		{
			var projectToBeDeleted = _unitOfWork.Project.Get(u => u.Id == id);
			if (projectToBeDeleted == null)
			{
				return Json(new { success = false, message = "Error while deleting" });
			}

			string projectPath = @"documents\projects\project-" + id;
			string finalPath = Path.Combine(_webHostEnvironment.WebRootPath, projectPath);

			if (Directory.Exists(finalPath))
			{
				string[] filePaths = Directory.GetFiles(finalPath);
				foreach (string filePath in filePaths)
				{
					System.IO.File.Delete(filePath);
				}

				Directory.Delete(finalPath);
			}

			_unitOfWork.Project.Remove(projectToBeDeleted);
			_unitOfWork.Save();

			return Json(new { success = true, message = "Delete Successful" });
		}
		#endregion
	}
}