using System;
using System.Collections.Generic;
using System.Linq;
using Coengineer.Portal.Models;
using NodaTime;
using Xunit;

namespace Coengineer.Portal.Shared.UnitTest
{
    public class NodatimeUtilityTest
    {
        [Fact]
        public void ConvertStringToInstant_WhenEmptyString_ShouldReturnNewInstant()
        {
            // Arrange
            var dateString = string.Empty;

            // Act
            var dateInstant = NodatimeUtility.ConvertStringToInstant(dateString);

            // Assert
            Assert.True(dateInstant == new Instant());
        }

        [Fact]
        public void ConvertStringToInstant_WhenWrongFormat_ShouldThrowArgumentException()
        {
            // Arrange
            var dateString = "1960/01/01 02:00:00 PM";

            // Act
            // Assert
            Assert.Throws<ArgumentException>(() => NodatimeUtility.ConvertStringToInstant(dateString));
        }

        [Fact]
        public void ConvertStringToInstant_WhenCorrectFormat_ShouldConvertToInstant()
        {
            // Arrange
            var dateString = "1960-01-01T14:00:00Z";

            // Act
            var dateInstant = NodatimeUtility.ConvertStringToInstant(dateString);

            // Assert
            Assert.True(dateInstant.GetType() == typeof(Instant));
            Assert.True(dateInstant != new Instant());
        }

        [Fact]
        public void ConvertStringToLocalTime_WhenEmptyString_ShouldReturnNewLocalTime()
        {
            // Arrange
            var stringTime = string.Empty;

            // Act
            var localTime = NodatimeUtility.ConvertStringToLocalTime(stringTime);

            // Assert
            Assert.True(localTime == new LocalTime());
        }

        [Fact]
        public void ConvertStringToLocalTime_WhenWrongFormat_ShouldThrowArgumentException()
        {
            // Arrange
            var stringTime = "02:00:00 PM";

            // Act
            // Assert
            Assert.Throws<ArgumentException>(() => NodatimeUtility.ConvertStringToLocalTime(stringTime));
        }

        [Fact]
        public void ConvertStringToLocalTime_WhenCorrectFormat_ShouldConvertToLocalTime()
        {
            // Arrange
            var stringTime = "14:00:00";

            // Act
            var localTime = NodatimeUtility.ConvertStringToLocalTime(stringTime);

            // Assert
            Assert.True(localTime.GetType() == typeof(LocalTime));
            Assert.True(localTime != new LocalTime());
        }

        [Fact]
        public void ConvertDateTimeToInstant_WhenDateTimeInput_ShoudlConvertToInstant()
        {
            // Arrange
            var dateTime = DateTime.Now;

            // Act
            var instant = NodatimeUtility.ConvertDateTimeToInstant(dateTime);

            // Assert
            Assert.True(instant.GetType() == typeof(Instant));
            Assert.True(instant != new Instant());
        }

        [Fact]
        public void GetBusinessDays_WhenFromDateGreaterThanToDate_ShouldProvideBusinessDayDifference()
        {
            // Arrange
            const decimal EXPECTED_RESULT = 4m;

            var from = NodatimeUtility.ConvertStringToInstant("2020-08-24T00:00:00Z");
            var to = NodatimeUtility.ConvertStringToInstant("2020-08-19T00:00:00Z");

            // Act
            var businessDaysDiff = NodatimeUtility.GetBusinessDays(from, to);

            // Assert
            Assert.True(businessDaysDiff == EXPECTED_RESULT);
        }

        [Fact]
        public void GetBusinessDays_WhenProperDateRange_ShouldProvideBusinessDayDifference()
        {
            // Arrange
            const decimal EXPECTED_RESULT = 7m;
            var from = NodatimeUtility.ConvertStringToInstant("2020-08-18T00:00:00Z");
            var to = NodatimeUtility.ConvertStringToInstant("2020-08-26T00:00:00Z");

            // Act
            var businessDaysDiff = NodatimeUtility.GetBusinessDays(from, to);

            // Assert
            Assert.True(businessDaysDiff == EXPECTED_RESULT);
        }

        [Fact]
        public void GetDateRangeDifference_WhenRangeIntersected_ShouldReturnIntersectingDayCount()
        {
            // Arrange
            const decimal EXPECTED_RESULT = 3m;
            var date1From = NodatimeUtility.ConvertStringToInstant("2020-08-09T00:00:00Z");
            var date1To = NodatimeUtility.ConvertStringToInstant("2020-08-15T00:00:00Z");
            var date2From = NodatimeUtility.ConvertStringToInstant("2020-08-12T00:00:00Z");
            var date2To = NodatimeUtility.ConvertStringToInstant("2020-08-19T00:00:00Z");

            // Act
            var intersectingBusinessDays = NodatimeUtility.GetDateRangeDifference(date1From, date1To, date2From, date2To);

            // Assert
            Assert.True(intersectingBusinessDays == EXPECTED_RESULT);
        }

        [Fact]
        public void GetDateRangeDifference_WhenRangeNotIntersected_ShouldReturnIntersectingDayCount()
        {
            // Arrange
            const decimal EXPECTED_RESULT = 0m;
            var date1From = NodatimeUtility.ConvertStringToInstant("2020-08-09T00:00:00Z");
            var date1To = NodatimeUtility.ConvertStringToInstant("2020-08-15T00:00:00Z");
            var date2From = NodatimeUtility.ConvertStringToInstant("2020-08-16T00:00:00Z");
            var date2To = NodatimeUtility.ConvertStringToInstant("2020-08-22T00:00:00Z");

            // Act
            var intersectingBusinessDays = NodatimeUtility.GetDateRangeDifference(date1From, date1To, date2From, date2To);

            // Assert
            Assert.True(intersectingBusinessDays == EXPECTED_RESULT);
        }

        [Fact]
        public void GetMinMaxFromEntities_WhenEntityWithoutDateRange_ShouldThrowMissingFieldException()
        {
            // Arrange
            var entities = new List<ProjectTaskDto>()
            {
                new ProjectTaskDto() { Name = "Task 1" },
                new ProjectTaskDto() { Name = "Task 2" }
            };

            // Act
            // Assert
            Assert.Throws<MissingFieldException>(() => NodatimeUtility.GetMinMaxFromEntities(entities, "DateFrom", "DateTo"));
        }

        [Fact]
        public void GetMinMaxFromEntities_WhenListIsEmpty_ShouldReturnNull()
        {
            // Arrange
            var entities = new List<TimesheetDto>();

            // Act
            var range = NodatimeUtility.GetMinMaxFromEntities(entities, nameof(TimesheetDto.DateFrom), nameof(TimesheetDto.DateTo));

            // Assert
            Assert.True(range == null);
        }

        [Fact]
        public void GetMinMaxFromEntities_WhenEntityWithDateRange_ShouldProvideMinMaxDates()
        {
            // Arrange
            var expectedMinDate = NodatimeUtility.ConvertStringToInstant("2018-01-24T00:00:00Z");
            var expectedMaxDate = NodatimeUtility.ConvertStringToInstant("2023-11-12T00:00:00Z");
            var entities = new List<TimesheetDto>()
            {
                new TimesheetDto()
                {
                    DateFrom = NodatimeUtility.ConvertStringToInstant("2020-01-01T00:00:00Z"),
                    DateTo = NodatimeUtility.ConvertStringToInstant("2020-01-10T00:00:00Z")
                },
                new TimesheetDto()
                {
                    DateFrom = expectedMinDate,
                    DateTo = NodatimeUtility.ConvertStringToInstant("2020-02-11T00:00:00Z")
                },
                new TimesheetDto()
                {
                    DateFrom = NodatimeUtility.ConvertStringToInstant("2020-10-11T00:00:00Z"),
                    DateTo = expectedMaxDate
                }
            };

            // Act
            var range = NodatimeUtility.GetMinMaxFromEntities(entities, nameof(TimesheetDto.DateFrom), nameof(TimesheetDto.DateTo));

            // Assert
            Assert.True(range != null);
            Assert.True(range.StartDate == expectedMinDate);
            Assert.True(range.EndDate == expectedMaxDate);
        }


        [Fact]
        public void GetMinMaxFromInstants_WhenListIsEMpty_ShouldReturnNull()
        {
            // Arrange
            var instants = new List<Instant>();

            // Act
            var range = NodatimeUtility.GetMinMaxFromInstants(instants);

            // Assert
            Assert.True(range == null);
        }

        [Fact]
        public void GetMinMaxFromInstants_WhenEntityWithDateRange_ShouldProvideMinMaxDates()
        {
            // Arrange
            var expectedMinDate = NodatimeUtility.ConvertStringToInstant("2018-01-24T00:00:00Z");
            var expectedMaxDate = NodatimeUtility.ConvertStringToInstant("2023-11-12T00:00:00Z");
            var instants = new List<Instant>()
            {
                expectedMinDate,
                expectedMaxDate,
                NodatimeUtility.ConvertStringToInstant("2020-01-24T00:00:00Z"),
                NodatimeUtility.ConvertStringToInstant("2019-12-25T00:00:00Z")
            };

            // Act
            var range = NodatimeUtility.GetMinMaxFromInstants(instants);

            // Assert
            Assert.True(range != null);
            Assert.True(range.StartDate == expectedMinDate);
            Assert.True(range.EndDate == expectedMaxDate);
        }

        [Fact]
        public void GetHoursDuration_WhenTimeInGreaterThanTimeOut_ShouldProvideTimeDuration()
        {
            // Arrange
            const decimal EXPECTED_RESULT = 9m;
            var timeIn = NodatimeUtility.ConvertStringToLocalTime("23:00:00");
            var timeOut = NodatimeUtility.ConvertStringToLocalTime("08:00:00");

            // Act
            var duration = NodatimeUtility.GetHoursDuration(timeIn, timeOut);

            // Assert
            Assert.True(duration == EXPECTED_RESULT);
        }

        [Fact]
        public void GetHoursDuration_WhenProperTimeRange_ShouldProvideTimeDuration()
        {
            // Arrange
            const decimal EXPECTED_RESULT = 4m;
            var timeIn = NodatimeUtility.ConvertStringToLocalTime("08:00:00");
            var timeOut = NodatimeUtility.ConvertStringToLocalTime("12:00:00");

            // Act
            var duration = NodatimeUtility.GetHoursDuration(timeIn, timeOut);

            // Assert
            Assert.True(duration == EXPECTED_RESULT);
        }

        [Fact]
        public void GetLastWeek_WhenProper_ShouldGiveCurrentDateMinusOneWeek()
        {
            // Arrange
            var dateToday = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);

            // Act
            var lastWeekFromToday = NodatimeUtility.GetLastWeek();

            // Assert
            Assert.Equal((dateToday.InUtc().Date - lastWeekFromToday.InUtc().Date).Days, ApiConstants.DaysInWeek);
        }

        [Fact]
        public void ConvertToDateString_WhereDateProvided_ShouldGiveConvertedString()
        {
            // Arrange
            var dateToday = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);

            // Act
            var dateTodayString = NodatimeUtility.ConvertToDateString(dateToday);

            // Assert
            Assert.IsType<string>(dateTodayString);
        }

        [Fact]
        public void GetDatesInBetween_WhenIncludeWeekends_ShouldGiveDatesWithWeekends()
        {
            // Arrange
            var march1 = Instant.FromDateTimeOffset(new DateTimeOffset(2021, 3, 1, 0, 0, 0, new TimeSpan(0, 0, 0)));
            var march13 = Instant.FromDateTimeOffset(new DateTimeOffset(2021, 3, 13, 0, 0, 0, new TimeSpan(0, 0, 0)));

            // Act
            var dates = NodatimeUtility.GetDatesInBetween(march1, march13, true);

            // Assert
            Assert.Equal(march1, dates.FirstOrDefault());
            Assert.Equal(march13, dates.LastOrDefault());
            Assert.Equal(13, dates.Count());
        }

        [Fact]
        public void GetDatesInBetween_WhenExcludeWeekends_ShouldGiveDatesWithoutWeekends()
        {
            // Arrange
            var march1 = Instant.FromDateTimeOffset(new DateTimeOffset(2021, 3, 1, 0, 0, 0, new TimeSpan(0, 0, 0)));
            var march12 = Instant.FromDateTimeOffset(new DateTimeOffset(2021, 3, 12, 0, 0, 0, new TimeSpan(0, 0, 0)));
            var march13 = Instant.FromDateTimeOffset(new DateTimeOffset(2021, 3, 13, 0, 0, 0, new TimeSpan(0, 0, 0)));

            // Act
            var dates = NodatimeUtility.GetDatesInBetween(march1, march13);

            // Assert
            Assert.Equal(march1, dates.FirstOrDefault());
            Assert.Equal(march12, dates.LastOrDefault());
            Assert.NotEqual(march13, dates.LastOrDefault());
            Assert.Equal(10, dates.Count());
        }

        [Fact]
        public void GetEndOfWeekByDate_WhenProvidedDate_ShouldGiveEndWeek()
        {
            // Arrange
            var date = Instant.FromDateTimeOffset(new DateTimeOffset(2021, 3, 3, 0, 0, 0, new TimeSpan(0, 0, 0)));
            var startDate = Instant.FromDateTimeOffset(new DateTimeOffset(2021, 3, 1, 0, 0, 0, new TimeSpan(0, 0, 0)));
            var endDate = Instant.FromDateTimeOffset(new DateTimeOffset(2021, 3, 7, 0, 0, 0, new TimeSpan(0, 0, 0)));

            // Act
            var weekRange = NodatimeUtility.GetWeekRangeByDate(date);

            // Assert
            Assert.Equal(startDate, weekRange.StartDate);
            Assert.Equal(endDate, weekRange.EndDate);
        }

        [Fact]
        public void GetWeeksInMonthByDate_WhenDateProvide_ShouldGiveWeeks()
        {
            // Arrange
            var date = Instant.FromDateTimeOffset(DateTimeOffset.UtcNow);
            var startDate = Instant.FromDateTimeOffset(
                new DateTimeOffset(
                    date.InUtc().Year,
                    date.InUtc().Month,
                    1,
                    0, 0, 0, new TimeSpan(0, 0, 0)));
            var endDate = Instant.FromDateTimeOffset(
                new DateTimeOffset(
                    date.InUtc().Year,
                    date.InUtc().Month + 1,
                    1,
                    0, 0, 0, new TimeSpan(0, 0, 0)))
                .Minus(Duration.FromDays(1));

            // Act
            var weeks = NodatimeUtility.GetWeeksInMonthByDate(date);

            // Assert
            Assert.Equal(4, weeks.Count);
            Assert.Equal(startDate, weeks.FirstOrDefault().StartDate);
            Assert.Equal(endDate, weeks.LastOrDefault().EndDate);
        }
    }
}
