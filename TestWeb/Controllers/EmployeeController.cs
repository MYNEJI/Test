using Microsoft.AspNetCore.Mvc;
using Test.Models;
using TestWeb.DataAccess.Data;
using TestWeb.DataAccess.Repository.IRepository;

namespace TestWeb.Controllers
{
	/// <summary>
	/// Controller to manage Employee entities.
	/// </summary>
	public class EmployeeController : Controller
	{
		private readonly IUnitOfWork _unitOfWork;
		public EmployeeController(IUnitOfWork unitOfWork)
		{
			_unitOfWork = unitOfWork;
		}
		public IActionResult Index()
		{
			var objEmployeeList = _unitOfWork.Employee.GetAll().ToList();
			return View(objEmployeeList);
		}
		public IActionResult Create()
		{
			return View();
		}
		[HttpPost]
		public IActionResult Create(Employee obj)
		{
			if (ModelState.IsValid)
			{
				_unitOfWork.Employee.Add(obj);
				_unitOfWork.Save();
				TempData["success"] = "Employee created successfully";
				return RedirectToAction("Index");
			}
			return View();
		}
		public IActionResult Edit(int? id)
		{
			if (id == null || id == 0)
			{
				return NotFound();
			}
			var employeeFromDb = _unitOfWork.Employee.Get(u => u.Id == id);

			if (employeeFromDb == null)
			{
				return NotFound();
			}
			return View(employeeFromDb);
		}
		[HttpPost]
		public IActionResult Edit(Employee obj)
		{
			if (ModelState.IsValid)
			{
				_unitOfWork.Employee.Update(obj);
				_unitOfWork.Save();
				TempData["success"] = "Employee updated successfully";
				return RedirectToAction("Index");
			}
			return View();

		}

		public IActionResult Delete(int? id)
		{
			if (id == null || id == 0)
			{
				return NotFound();
			}
			var employeeFromDb = _unitOfWork.Employee.Get(u => u.Id == id);

			if (employeeFromDb == null)
			{
				return NotFound();
			}
			return View(employeeFromDb);
		}

		[HttpPost, ActionName("Delete")]
		public IActionResult DeletePOST(int? id)
		{
			var obj = _unitOfWork.Employee.Get(u => u.Id == id);
			if (obj == null)
			{
				return NotFound();
			}
			_unitOfWork.Employee.Remove(obj);
			_unitOfWork.Save();
			TempData["success"] = "Employee deleted successfully";
			return RedirectToAction("Index");
		}
	}
}
