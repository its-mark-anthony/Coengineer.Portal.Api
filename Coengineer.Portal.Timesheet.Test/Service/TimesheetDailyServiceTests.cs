using System;
using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared.Extentions;
using Coengineer.Portal.Timesheet.Domain;
using LightInject;
using Xunit;

namespace Coengineer.Portal.Timesheet.Test
{
    public class TimesheetDailyServiceTests
    {
        private readonly ITimesheetDailyService _timesheetServiceDailySvc;
        private readonly IMapper _mapper;

        //[SetUp] TODO: Setup in xUnit?
        public TimesheetDailyServiceTests()
        {
            var container = new ServiceContainer();
            container.RegisterFrom<CompositionRoot>();

            _mapper = container.GetInstance<IMapper>();
            _timesheetServiceDailySvc = container.GetInstance<ITimesheetDailyService>();
        }

        [Fact]
        public void RetrieveFromDb_RetrieveById()
        {
            // Arrange
            var oldId = Guid.NewGuid();         // TODO: Exisitng ID

            // Act
            var timesheetDaily = _timesheetServiceDailySvc.GetTimesheetDailyAsync(oldId);

            // Assert
            Assert.True(timesheetDaily.Result.IsSuccessful);
            Assert.True(timesheetDaily.Result.Data.Id == oldId);
        }

        [Fact]
        public void RetrieveFromDb_RetrieveByField()
        {
            // TODO: Is this necessary?
            // Arrange
            // Act
            // Assert
        }

        [Fact]
        public void SaveToDb_CreateNew()
        {
            // Arrange
            var timesheetEntry = new TimesheetDailyCreateDto()
            {
                TimesheetWeeklyId = Guid.NewGuid(),

                CreatedOn = DateTime.UtcNow.GetDateTime(),
                CreatedBy = "Admin",
                CreatorId = new Guid(),
            };

            // Act
            var createdTimesheetDaily = _timesheetServiceDailySvc.CreateTimesheetDailyAsync(timesheetEntry);

            // Assert
            Assert.True(createdTimesheetDaily.Result.IsSuccessful);
            Assert.True(createdTimesheetDaily.Result.Data.Id != Guid.Empty);
        }

        [Fact]
        public void SaveToDb_PersistChanges()
        {
            // Arrange
            var oldId = Guid.NewGuid();     // TODO: Exisitng ID;
            var oldTimesheetDaily = _timesheetServiceDailySvc.GetTimesheetDailyAsync(oldId).Result.Data;
            var timesheetDaily = _mapper.Map<TimesheetDailyUpdateDto>(oldTimesheetDaily);
            timesheetDaily.TimesheetWeeklyId = Guid.NewGuid();

            // Act
            var updateTimesheetDaily = _timesheetServiceDailySvc.UpdateTimesheetDailyAsync(oldId, timesheetDaily);

            // Assert
            Assert.True(updateTimesheetDaily.Result.IsSuccessful);
            Assert.True(updateTimesheetDaily.Result.Data.TimesheetWeeklyId != oldTimesheetDaily.TimesheetWeeklyId);
        }

        [Fact]
        public void SaveToDb_DeletedDaily()
        {
            // Arrange
            var oldId = Guid.NewGuid();     // TODO: Existing ID

            // Act
            var deletedTimesheetDaily = _timesheetServiceDailySvc.DeleteTimesheetDailyAsync(oldId);

            // Assert
            Assert.True(deletedTimesheetDaily.Result.IsSuccessful);
            Assert.True(deletedTimesheetDaily.Result.Data.IsDeleted);
        }
    }
}
