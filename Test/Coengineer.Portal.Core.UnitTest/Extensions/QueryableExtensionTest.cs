using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Xunit;

namespace Coengineer.Portal.Core.UnitTest.Extensions
{
    public class QueryableExtensionTest
    {
        [Fact]
        public void ApplyPaging_WhenFirstPage_ShouldReturnDataFromFirstPage()
        {
            // Arrange
            var paging = new Paging(1, 3);
            var data = GetTestList();

            // Act
            var pagedData = data.ApplyPaging(paging);

            // Assert
            Assert.Contains("#01", pagedData.First().Name);
            Assert.Contains("#04", pagedData.Last().Name);
            Assert.True(pagedData.Count() == 3);
        }

        [Fact]
        public void ApplyPaging_WhenSpecificPage_ShouldReturnDataFromSpecificPage()
        {
            // Arrange
            var paging = new Paging(4, 3);
            var data = GetTestList();

            // Act
            var pagedData = data.ApplyPaging(paging);

            // Assert
            Assert.Contains("#10", pagedData.Last().Name);
            Assert.True(pagedData.Count() == 1);
        }

        [Fact]
        public void ApplyFiltering_WhenQueryIsEmpty_ShouldReturnAllData()
        {
            // Arrange
            var data = GetTestList();
            var query = string.Empty;

            // Act
            var filteredData = data.ApplyFiltering(query);

            // Assert
            Assert.True(filteredData.Count() == data.Count());
        }

        [Fact]
        public void ApplyFiltering_WhenQueryDoesnMatchEntity_ShouldReturnAllData()
        {
            // Arrange
            var data = GetTestList();
            var query = $"{{ \"$or\": [{{\"timesheet_id\": \"{ Guid.NewGuid() }\"}}, {{\"template_id\": \"{ Guid.NewGuid() }\"}}] }}";

            // Act
            var filteredData = data.ApplyFiltering(query);

            // Assert
            Assert.True(filteredData.Count() == data.Count());
        }

        [Fact]
        public void ApplyFiltering_WhenQueryIsInvalid_ShouldThrowException()
        {
            // Arrange
            var data = GetTestList();
            var query = "This is an invalid query";

            // Act
            // Assert
            Assert.Throws<JsonException>(() => data.ApplyFiltering(query));
        }

        [Fact]
        public void ApplyFiltering_WhenQueryIsValid_ShouldReturnFilteredData()
        {
            // Arrange
            var data = GetTestList();
            var query = $"{{ \"$or\": [{{\"{ nameof(ProjectTaskDto.Name).ToCamelCase() }\": \"Project Task #01\"}}, {{\"{ nameof(ProjectTaskDto.Name).ToCamelCase() }\": \"Project Task #03\"}}] }}";

            // Act
            var filteredData = data.ApplyFiltering(query);

            // Assert
            Assert.True(filteredData.Count() == 2);
            Assert.Contains("#01", filteredData.First().Name);
            Assert.Contains("#03", filteredData.Last().Name);
        }

        [Fact]
        public void IncludeOrderByCollection_WhenOrdersIsNull_ShouldReturnDataAsIs()
        {
            // Arrange
            var data = GetTestList();

            // Act
            var orderedData = data.IncludeOrderByCollection(null);

            // Assert
            for(var index = 0; index < data.Count(); index++)
                Assert.Equal(data.ElementAt(0).Name, orderedData.ElementAt(0).Name);
        }

        [Fact]
        public void IncludeOrderByCollection_WhenDataIsProper_ShouldReturnOrderedData()
        {
            // Arrange
            var index = 10;
            var data = GetTestList();
            var orders = new OrderByCollection<ProjectTaskDto>(SortOrder.Descending, task => task.Name);

            // Act
            var orderedData = data.IncludeOrderByCollection(orders);

            // Assert
            foreach (var oData in orderedData)
            {
                Assert.Contains($"#{ index.ToString().PadLeft(2, '0') }", oData.Name);
                index--;
            }
        }

        [Fact]
        public void ToOrderedHashset_WhenDataIsProper_ShouldReturnSortedConvertedData()
        {
            // Arrange
            var index = 0;
            var data = GetTestList();

            // Act
            var orderedData = data.ToOrderedHashset(task => task.Name);

            // Assert
            foreach (var oData in orderedData)
            {
                index++;
                Assert.Contains($"#{ index.ToString().PadLeft(2, '0') }", oData.Name);
            }
        }

        [Fact]
        public void ConditionalWhere_When_Should()
        {

        }

        private IQueryable<ProjectTaskDto> GetTestList()
        {
            return new List<ProjectTaskDto>()
            {
                new ProjectTaskDto() { Id = Guid.NewGuid(), Name = "Project Task #01" },
                new ProjectTaskDto() { Id = Guid.NewGuid(), Name = "Project Task #07" },
                new ProjectTaskDto() { Id = Guid.NewGuid(), Name = "Project Task #04" },
                new ProjectTaskDto() { Id = Guid.NewGuid(), Name = "Project Task #02" },
                new ProjectTaskDto() { Id = Guid.NewGuid(), Name = "Project Task #05" },
                new ProjectTaskDto() { Id = Guid.NewGuid(), Name = "Project Task #09" },
                new ProjectTaskDto() { Id = Guid.NewGuid(), Name = "Project Task #03" },
                new ProjectTaskDto() { Id = Guid.NewGuid(), Name = "Project Task #06" },
                new ProjectTaskDto() { Id = Guid.NewGuid(), Name = "Project Task #08" },
                new ProjectTaskDto() { Id = Guid.NewGuid(), Name = "Project Task #10" }
            }.AsQueryable();
        }
    }
}
