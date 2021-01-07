using System;
using System.Collections.Generic;
using Coengineer.Portal.Models;
using Coengineer.Portal.Timesheet.DataLayer;
using Xunit;

namespace Coengineer.Portal.Core.UnitTest
{
    public class EntityServiceBaseTest : EntityServiceBase<
        TimesheetDbContext,
        Timesheet.DataLayer.Timesheet,
        TimesheetDto,
        TimesheetDto,
        TimesheetSaveDto,
        TimesheetSaveDto,
        TimesheetsCriteria>
    {
        public EntityServiceBaseTest()
            : base(null, null)
        {
        }

        [Fact]
        public void ValidateProperties_WhenThereIsError_ShouldReturnUnprocessable()
        {
            // Arrange
            var timesheetCreate = new TimesheetSaveDto() {
                TimesheetDailies = new List<TimesheetSaveDailyDto>()
                {
                    new TimesheetSaveDailyDto()
                    {
                        TimesheetEntries = new List<TimesheetSaveEntryDto>()
                        {
                            new TimesheetSaveEntryDto()
                        }
                    }
                }
            };

            // Act
            var errorList = ValidateProperties(timesheetCreate);

            // Assert
            Assert.NotEmpty(errorList);
        }

        [Fact]
        public void ValidateProperties_WhenThereAreNoError_ShouldReturnEmptyError()
        {
            // Arrange
            var timesheetCreate = new TimesheetSaveDto()
            {
                TimesheetDailies = new List<TimesheetSaveDailyDto>()
                {
                    new TimesheetSaveDailyDto()
                    {
                        TimesheetEntries = new List<TimesheetSaveEntryDto>()
                        {
                            new TimesheetSaveEntryDto()
                            {
                                TaskId = Guid.NewGuid()
                            }
                        }
                    }
                }
            };

            // Act
            var errorList = ValidateProperties(timesheetCreate);

            // Assert
            Assert.Null(errorList);
        }
    }
}
