using System;
using AutoMapper;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared.Extentions;
using Coengineer.Portal.Timesheet.Domain;
using LightInject;
using Xunit;

namespace Coengineer.Portal.Timesheet.Test
{
    public class TimesheetEntryServiceTests
    {
        private readonly ITimesheetEntryService _timesheetServiceEntrySvc;
        private readonly IMapper _mapper;


        //[SetUp] TODO: Setup in xUnit?
        public TimesheetEntryServiceTests()
        {
            var container = new ServiceContainer();
            container.RegisterFrom<CompositionRoot>();

            _mapper = container.GetInstance<IMapper>();
            _timesheetServiceEntrySvc = container.GetInstance<ITimesheetEntryService>();
        }

        [Fact]
        public void RetrieveFromDb_RetrieveById()
        {
            // Arrange
            var oldId = Guid.NewGuid();         // TODO: Exisitng ID

            // Act
            var timesheetEntry = _timesheetServiceEntrySvc.GetTimesheetEntryAsync(oldId);

            // Assert
            Assert.True(timesheetEntry.Result.IsSuccessful);
            Assert.True(timesheetEntry.Result.Data.Id == oldId);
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
            var timesheetEntry = new TimesheetEntryCreateDto()
            {
                TimesheetDailyId = Guid.NewGuid(),
                TimeIn = "07:00",
                TimeOut = "12:00",
                ProjectId = Guid.NewGuid(),
                Comment = "Created xUnit Test Functions",

                CreatedOn = DateTime.UtcNow.GetDateTime(),
                CreatedBy = "Admin",
                CreatorId = new Guid(),
            };

            // Act
            var createdTimesheetEntry = _timesheetServiceEntrySvc.CreateTimesheetEntryAsync(timesheetEntry);

            // Assert
            Assert.True(createdTimesheetEntry.Result.IsSuccessful);
            Assert.True(createdTimesheetEntry.Result.Data.Id != Guid.Empty);
        }

        [Fact]
        public void SaveToDb_PersistChanges()
        {
            // Arrange
            var oldId = Guid.NewGuid();     // TODO: Exisitng ID;
            var oldTimesheetEntry = _timesheetServiceEntrySvc.GetTimesheetEntryAsync(oldId).Result.Data;
            var timesheetEntry = _mapper.Map<TimesheetEntryUpdateDto>(oldTimesheetEntry);
            timesheetEntry.TimeIn = "08:00";

            // Act
            var updatedTimesheetEntry = _timesheetServiceEntrySvc.UpdateTimesheetEntryAsync(oldId, timesheetEntry);

            // Assert
            Assert.True(updatedTimesheetEntry.Result.IsSuccessful);
            Assert.True(updatedTimesheetEntry.Result.Data.TimeIn != oldTimesheetEntry.TimeIn);
        }

        [Fact]
        public void SaveToDb_DeletedEntry()
        {
            // Arrange
            var oldId = Guid.NewGuid();     // TODO: Existing ID

            // Act
            var deletedTimesheetEntry = _timesheetServiceEntrySvc.DeleteTimesheetEntryAsync(oldId);

            // Assert
            Assert.True(deletedTimesheetEntry.Result.IsSuccessful);
            Assert.True(deletedTimesheetEntry.Result.Data.IsDeleted);
        }
    }
}
