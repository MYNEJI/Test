using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Models;

namespace TestWeb.DataAccess.Repository.IRepository
{
    public interface IProjectEmployeeRepository : IRepository<ProjectEmployee>
    {
        void Update(ProjectEmployee obj);
    }
}
