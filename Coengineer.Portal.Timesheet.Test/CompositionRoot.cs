using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Coengineer.Portal.Timesheet.Api;
using Coengineer.Portal.Timesheet.Service;
using LightInject;

namespace Coengineer.Portal.Timesheet.Test
{
    internal class CompositionRoot : ICompositionRoot
    {
        public void Compose(IServiceRegistry serviceRegistry)
        {
            var mapperConfig = new MapperConfiguration(mapperConfigExpression => mapperConfigExpression.AddProfile(typeof(ApiMappingProfile)));
            serviceRegistry.Register(svcFactory => mapperConfig.CreateMapper());

            serviceRegistry.Register<ITimesheetService, TimesheetService>(new PerRequestLifeTime());
            serviceRegistry.Register<ITimesheetDailyService, TimesheetDailyService>(new PerRequestLifeTime());
            serviceRegistry.Register<ITimesheetEntryService, TimesheetEntryService>(new PerRequestLifeTime());
        }
    }
}
