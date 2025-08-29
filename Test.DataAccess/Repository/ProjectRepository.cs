using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Test.Models;
using TestWeb.DataAccess.Data;
using TestWeb.DataAccess.Repository.IRepository;

namespace TestWeb.DataAccess.Repository
{
    public class ProjectRepository : Repository<Project>, IProjectRepository
    {
        private ApplicationDbContext _db;
        public ProjectRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

		public void Update(Project obj)
		{
			var objFromDb = _db.Projects.FirstOrDefault(u => u.Id == obj.Id);
			if (objFromDb != null)
			{
				objFromDb.Name = obj.Name;
				objFromDb.CustomerCompany = obj.CustomerCompany;
				objFromDb.ExecutorCompany = obj.ExecutorCompany;
				objFromDb.StartDate = obj.StartDate;
				objFromDb.EndDate = obj.EndDate;
				objFromDb.Priority = obj.Priority;
				objFromDb.ManagerId = obj.ManagerId;
				//objFromDb.ProductImages = obj.ProductImages;
			}
		}
	}
}
