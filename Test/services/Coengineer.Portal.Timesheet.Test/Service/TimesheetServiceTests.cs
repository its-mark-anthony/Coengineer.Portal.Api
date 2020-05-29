using System;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Timesheet.Domain;
using LightInject;
using Xunit;

namespace Coengineer.Portal.Timesheet.Test
{
    public class TimesheetServiceTests
    {
        private readonly ITimesheetService _timesheetServiceSvc;
        private readonly IMapper _mapper;

        //[SetUp] TODO: Setup in xUnit?
        public TimesheetServiceTests()
        {
            var container = new ServiceContainer();
            container.RegisterFrom<CompositionRoot>();

            _mapper = container.GetInstance<IMapper>();
            _timesheetServiceSvc = container.GetInstance<ITimesheetService>();
        }

        [Fact]
        public void RetrieveFromDb_RetrieveById()
        {
            // Arrange
            var oldId = Guid.NewGuid();         // TODO: Exisitng ID

            // Act
            var timesheet = _timesheetServiceSvc.GetTimesheetAsync(oldId);

            // Assert
            Assert.True(timesheet.Result.IsSuccessful);
            Assert.True(timesheet.Result.Data.Id == oldId);
        }

        [Fact]
        public void RetrieveFromDb_RetrieveByField()
        {
            // TODO: Is this necessary?
            // Arrange
            // Act
            // Assert
        }
    }
}
