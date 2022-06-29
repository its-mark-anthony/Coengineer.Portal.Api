using Coengineer.Portal.Models;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class CompanyMapping
    {
        public static CompanyDto MapToCompanyDto(Company company)
        {
            return company == null ? null : new CompanyDto
            {
                Id = company.Id,
                Name = company.Name,
            };
        }
    }
}
