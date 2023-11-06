using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coengineer.Portal.Administration.DataLayer
{
    public class GeneralSettingCompanyConfiguration : IEntityTypeConfiguration<SettingCompany>
    {
        public void Configure(EntityTypeBuilder<SettingCompany> builder)
        {

        }
    }
}