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
    public class ProjectEmployeeRepository : Repository<ProjectEmployee>, IProjectEmployeeRepository
	{
        private ApplicationDbContext _db;
        public ProjectEmployeeRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }        

        public void Update(ProjectEmployee obj)
        {
            _db.ProjectEmployees.Update(obj);
        }
    }
}
