using System;
using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared.Extentions;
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

        [Fact]
        public void SaveToDb_CreateNew()
        {
            // Arrange
            var timesheet = new TimesheetCreateDto()
            {
                Status = Shared.TimesheetStatusCode.WaitingForApproval,
                ApprovalSequenceNumber = 0,
                DateFrom = new DateTime(2020, 3, 16).GetDateTime(),
                DateTo = new DateTime(2020, 3, 22).GetDateTime(),

                CreatedOn = DateTime.UtcNow.GetDateTime(),
                CreatedBy = "Admin",
                CreatorId = new Guid(),
            };

            // Act
            var createdTimesheet = _timesheetServiceSvc.CreateTimesheetAsync(timesheet);

            // Assert
            Assert.True(createdTimesheet.Result.IsSuccessful);
            Assert.True(createdTimesheet.Result.Data.Id != Guid.Empty);
        }

        [Fact]
        public void SaveToDb_PersistChanges()
        {
            // Arrange
            var oldId = Guid.NewGuid();     // TODO: Exisitng ID;
            var oldTimesheet = _timesheetServiceSvc.GetTimesheetAsync(oldId).Result.Data;
            var timesheet = _mapper.Map<TimesheetUpdateDto>(oldTimesheet);
            timesheet.Status = Shared.TimesheetStatusCode.Approved;

            // Act
            var updateTimesheetDaily = _timesheetServiceSvc.UpdateTimesheetAsync(oldId, timesheet);

            // Assert
            Assert.True(updateTimesheetDaily.Result.IsSuccessful);
            Assert.True(updateTimesheetDaily.Result.Data.Status != oldTimesheet.Status);
        }

        [Fact]
        public void SaveToDb_DeletedDaily()
        {
            // Arrange
            var oldId = Guid.NewGuid();     // TODO: Existing ID

            // Act
            var deletedTimesheet = _timesheetServiceSvc.DeleteTimesheetAsync(oldId);

            // Assert
            Assert.True(deletedTimesheet.Result.IsSuccessful);
            Assert.True(deletedTimesheet.Result.Data.IsDeleted);
        }
    }
}
