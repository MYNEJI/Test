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
    public class ProjectDocumentRepository : Repository<ProjectDocument>, IProjectDocumentRepository
	{
        private ApplicationDbContext _db;
        public ProjectDocumentRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }        

        public void Update(ProjectDocument obj)
        {
            _db.ProjectDocuments.Update(obj);
        }
    }
}
