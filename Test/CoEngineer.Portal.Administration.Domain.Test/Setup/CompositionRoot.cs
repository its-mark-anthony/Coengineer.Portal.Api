using AutoMapper;
using Coengineer.Portal.Administration;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Administration.Domain;
using Coengineer.Portal.Core;
using LightInject;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;

namespace CoEngineer.Portal.Administration.Domain.Test
{
    public class CompositionRoot : ICompositionRoot
    {
        public void Compose(IServiceRegistry serviceRegistry)
        {
            // Mock Mapper
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(typeof(MockApiMappingProfile));
                cfg.AddProfile(typeof(MockApprovalMappingProfile));
                cfg.AddProfile(typeof(MockJobMappingProfile));
                cfg.AddProfile(typeof(MockSettingsMappingProfile));
            });
            serviceRegistry.Register(c => config.CreateMapper());

            // Logger
            serviceRegistry.Register(typeof(ILogger<>), typeof(MockLogger<>));

            // Db Context
            var options = new DbContextOptionsBuilder<DbContextBase>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .EnableSensitiveDataLogging()
                .Options;
            var context = new AdministrationDbContext(options);
            serviceRegistry.Register(_ => context);

            // Services
            serviceRegistry.Register<IUserService, UserService>();
            serviceRegistry.Register<IRoleService, RoleService>();
            serviceRegistry.Register<IApproverService, ApproverService>();
            serviceRegistry.Register<IApprovalService, ApprovalService>();
            serviceRegistry.Register<IApprovalPathService, ApprovalPathService>();
            serviceRegistry.Register<IModuleService, ModuleService>();
            serviceRegistry.Register<IReportsService, ReportsService>();
            serviceRegistry.Register<ICompanyService, CompanyService>();
            serviceRegistry.Register<IDepartmentService, DepartmentService>();
            serviceRegistry.Register<IPositionService, PositionService>();
            serviceRegistry.Register<IProjectManagerService, ProjectManagerService>();
            serviceRegistry.Register<IJobService, JobService>();

            // Create Mock Data
            DataSeeder.CreateSeedData(context);
        }
    }
}
