using Coengineer.Portal.Shared;
using Xunit;

namespace Coengineer.Portal.Core.UnitTest
{
    public class StringExtensionTest
    {
        [Fact]
        public void ToSnakeCase_WhenNull_ShouldReturnAsIs()
        {
            // Arrange
            string stringValue = null;

            // Act
            var convertedString = stringValue.ToSnakeCase();
            
            // Assert
            Assert.Null(convertedString);
        }

        [Fact]
        public void ToSnakeCase_WhenProper_ShouldReturnSnakeCasedString()
        {
            // Arrange
            var expectedString = "this_is_an_example";
            var stringValue = "ThisIsAnExample";

            // Act
            var convertedString = stringValue.ToSnakeCase();

            // Assert
            Assert.Equal(expectedString, convertedString);
        }

        [Fact]
        public void ToCamelCase_WhenNull_ShouldReturnAsIs()
        {
            // Arrange
            string stringValue = null;

            // Act
            var convertedString = stringValue.ToCamelCase();

            // Assert
            Assert.Null(convertedString);
        }

        [Fact]
        public void ToCamelCase_WhenProper_ShouldReturnCamelCasedString()
        {
            // Arrange
            var expectedString = "thisIsAnExample";
            var stringValue = "ThisIsAnExample";

            // Act
            var convertedString = stringValue.ToCamelCase();

            // Assert
            Assert.Equal(expectedString, convertedString);
        }

        [Fact]
        public void ToPascalCase_WhenNull_ShouldReturnAsIs()
        {
            // Arrange
            string stringValue = null;

            // Act
            var convertedString = stringValue.ToPascalCase();

            // Assert
            Assert.Null(convertedString);
        }

        [Fact]
        public void ToPascalCase_WhenProper_ShouldReturnPascalCasedString()
        {
            // Arrange
            var expectedString = "ThisIsAnExample";
            var stringValue = "this is an example";

            // Act
            var convertedString = stringValue.ToPascalCase();

            // Assert
            Assert.Equal(expectedString, convertedString);
        }

        [Fact]
        public void ToEnum_WhenEmptyString_ShouldReturnNull()
        {
            // Arrange
            string stringValue = null;

            // Act
            var convertedEnum = stringValue.ToEnum(typeof(ApprovalStatus));

            // Assert
            Assert.Null(convertedEnum);
        }

        [Fact]
        public void ToEnum_WhenTypeIsNotEnum_ShouldReturnNull()
        {
            // Arrange
            string stringValue = "NotSubmitted";

            // Act
            var convertedEnum = stringValue.ToEnum(typeof(string));

            // Assert
            Assert.Null(convertedEnum);
        }

        [Fact]
        public void ToEnum_WhenStringNotExistInEnum_ShouldReturnNull()
        {
            // Arrange
            string stringValue = "NotSubmitted";

            // Act
            var convertedEnum = stringValue.ToEnum(typeof(ProjectStatus));

            // Assert
            Assert.Null(convertedEnum);
        }

        [Fact]
        public void ToEnum_WhenProper_ShouldEnumObject()
        {
            // Arrange
            string stringValue = "NotSubmitted";

            // Act
            var convertedEnum = stringValue.ToEnum(typeof(ApprovalStatus));

            // Assert
            Assert.Equal(ApprovalStatus.Drafted, convertedEnum);
        }

        [Fact]
        public void TestTest()
        {
            var criteria = new Test()
            {
                Stupid = false,
                Idiot = true
            };

            var query = criteria.ToQueryParameter();
        }
    }

    public class Test : Models.EntityBaseCriteria
    {
        public bool Stupid { get; set; }
        public bool Idiot { get; set; }
    }
}

