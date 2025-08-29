using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestWeb.DataAccess.Data;
using TestWeb.DataAccess.Repository.IRepository;

namespace TestWeb.DataAccess.Repository
{
	/// <summary>
	/// Implements the Unit of Work pattern to manage repositories 
    /// and commit changes to the database.
	/// </summary>
	public class UnitOfWork : IUnitOfWork
    {
        private ApplicationDbContext _db;
        public IEmployeeRepository Employee { get; private set; }
        public IProjectRepository Project { get; private set; }
        public IProjectDocumentRepository ProjectDocument { get; private set; }
        public IProjectEmployeeRepository ProjectEmployee { get; private set; }
        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            Employee = new EmployeeRepository(_db);
			Project = new ProjectRepository(_db);
			ProjectEmployee = new ProjectEmployeeRepository(_db);
			ProjectDocument = new ProjectDocumentRepository(_db); 
        }

        public void Save()
        {
            _db.SaveChanges();
        }
    }
}
