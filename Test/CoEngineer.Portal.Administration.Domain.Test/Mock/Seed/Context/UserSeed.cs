using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoEngineer.Portal.Administration.Domain.Test
{
    public class UserSeed : IDataSeed
    {
        public void CreateMockData(DbContextBase context)
        {
            var company = context.Set<Company>().FirstOrDefault();
            var department = context.Set<CompanyDepartment>().FirstOrDefault(entity => entity.CompanyId == company.Id);

            context.Set<User>().AddRange(
                new User()
                {
                    Email = "approver.1@coengineer.com",
                    FirstName = "Approver #1",
                    LastName = "Coengineer",
                    CompanyId = company.Id,
                    DepartmentId = department.Id,
                    IsActive = true
                },
                new User()
                {
                    Email = "approver.2@coengineer.com",
                    FirstName = "Approver #2",
                    LastName = "Coengineer",
                    CompanyId = company.Id,
                    DepartmentId = department.Id,
                    IsActive = true
                },
                new User()
                {
                    Email = "approver.3@coengineer.com",
                    FirstName = "Approver #3",
                    LastName = "Coengineer",
                    CompanyId = company.Id,
                    DepartmentId = department.Id,
                    IsActive = true
                },
                new User()
                {
                    Email = "user.1@coengineer.com",
                    FirstName = "User #1",
                    LastName = "Coengineer",
                    CompanyId = company.Id,
                    DepartmentId = department.Id,
                    IsActive = true
                },
                new User()
                {
                    Email = "user.2@coengineer.com",
                    FirstName = "User #2",
                    LastName = "Coengineer",
                    CompanyId = company.Id,
                    DepartmentId = department.Id,
                    IsActive = true
                }
            );
        }
    }
}
