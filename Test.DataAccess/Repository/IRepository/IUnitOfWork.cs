using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestWeb.DataAccess.Repository.IRepository
{
	/// <summary>
	/// Defines a unit-of-work contract for coordinating repositories
	/// and committing changes as a single transaction.
	/// </summary>
	public interface IUnitOfWork
    {
        IEmployeeRepository Employee { get; }
		IProjectRepository Project { get; }
		IProjectDocumentRepository ProjectDocument { get; }
		IProjectEmployeeRepository ProjectEmployee { get; }
        void Save();
    }
}