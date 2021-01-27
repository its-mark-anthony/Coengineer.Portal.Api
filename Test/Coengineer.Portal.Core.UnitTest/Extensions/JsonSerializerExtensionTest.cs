using System;
using System.Text.Json;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Xunit;

namespace Coengineer.Portal.Core.UnitTest
{
    public class JsonSerializerExtensionTest
    {
        [Fact]
        public void SerializeEntity_WhenProperEntity_ShouldReturnJsonString()
        {
            // Arrange
            var taskDto = new ProjectTaskDto()
            {
                Id = new Guid("12345678-1234-1234-1234-012345678901"),
                Name = "Task Name"
            };

            // Act
            var json = taskDto.SerializeEntity();

            // Assert
            Assert.Contains(nameof(ProjectTaskDto.Id), json);
            Assert.Contains(nameof(ProjectTaskDto.Name), json);
        }

        [Fact]
        public void DeserializeEntity_WhenStringIsValid_ShoudlReturnEntity()
        {
            // Arrange
            var json = "{ \"id\": \"12345678-1234-1234-1234-012345678901\", \"name\": \"Task Name\" }";

            // Act
            var taskDto = json.DeserializeEntity<ProjectTaskDto>();

            // Assert
            Assert.True(taskDto.Id.Equals(new Guid("12345678-1234-1234-1234-012345678901")));
            Assert.True(taskDto.Name.Equals("Task Name"));
        }

        [Fact]
        public void DeserializeEntity_WhenStringIsEmpty_ShouldThrowJsonException()
        {
            // Arrange
            var json = string.Empty;

            // Act
            // Assert
            Assert.Throws<JsonException>(() => json.DeserializeEntity<ProjectTaskDto>());
        }

        [Fact]
        public void DeserializeEntity_WhenStringIsInvalidEntity_ShouldHaveEmptyProperty()
        {
            // Arrange
            var json = "{ \"key\": \"12345\" }";

            // Act
            var taskDto = json.DeserializeEntity<ProjectTaskDto>();

            // Assert
            Assert.True(taskDto.Id == Guid.Empty);
            Assert.True(string.IsNullOrWhiteSpace(taskDto.Name));
        }

        [Fact]
        public void DeserializeEntity_WhenStringIsInvalidJson_ShouldThrowJsonException()
        {
            // Arrange
            var json = "This is not a json";

            // Act
            // Assert
            Assert.Throws<JsonException>(() => json.DeserializeEntity<ProjectTaskDto>());
        }

        [Fact]
        public void TryDeserializeEntity_WhenStringIsValid_ShouldReturnTrue()
        {
            // Arrange
            var json = "{ \"id\": \"12345678-1234-1234-1234-012345678901\", \"name\": \"Task Name\" }";

            // Act
            var taskDto = new ProjectTaskDto();
            var result = json.TryDeserializeEntity(out taskDto);

            // Assert
            Assert.True(result);
            Assert.True(taskDto.Id.Equals(new Guid("12345678-1234-1234-1234-012345678901")));
            Assert.True(taskDto.Name.Equals("Task Name"));
        }


        [Fact]
        public void TryDeserializeEntity_WhenStringIsEmpty_ShouldReturnFalse()
        {
            // Arrange
            var json = string.Empty;

            // Act
            var taskDto = new ProjectTaskDto();
            var result = json.TryDeserializeEntity(out taskDto);

            // Assert
            Assert.False(result);
            Assert.Null(taskDto);
        }

        [Fact]
        public void TryDeserializeEntity_WhenStringIsInvalidEntity_ShouldReturnTrue()
        {
            // Arrange
            var json = "{ \"key\": \"12345\" }";

            // Act
            var taskDto = new ProjectTaskDto();
            var result = json.TryDeserializeEntity(out taskDto);

            // Assert
            Assert.True(result);
            Assert.True(taskDto.Id == Guid.Empty);
            Assert.True(string.IsNullOrWhiteSpace(taskDto.Name));
        }

        [Fact]
        public void TryDeserializeEntity_WhenStringIsInvalidJson_ShouldReturnFalse()
        {
            // Arrange
            var json = "This is not a json";

            // Act
            var taskDto = new ProjectTaskDto();
            var result = json.TryDeserializeEntity(out taskDto);

            // Assert
            Assert.False(result);
            Assert.Null(taskDto);
        }
    }
}
