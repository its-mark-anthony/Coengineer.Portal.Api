using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Coengineer.Portal.Shared.UnitTest
{
    public class ComparisonUtilityTest
    {
        [Fact]
        public void IgnoreCaseContains_WhenValueExist_ShouldReturnTrue()
        {
            // Arrange
            var fieldValues = new List<string>()
            {
                "First",
                "second",
                "THIRD"
            };

            // Act
            var result1 = ComparisonUtility.IgnoreCaseContains(fieldValues, "first");
            var result2 = ComparisonUtility.IgnoreCaseContains(fieldValues, "SECOND");
            var result3 = ComparisonUtility.IgnoreCaseContains(fieldValues, "ThirD");

            // Assert
            Assert.True(result1);
            Assert.True(result2);
            Assert.True(result3);
        }

        [Fact]
        public void IgnoreCaseContains_WhenValueNotExist_ShouldReturnFalse()
        {
            // Arrange
            var fieldValues = new List<string>()
            {
                "First1",
                "second2",
                "THIRD3"
            };

            // Act
            var result1 = ComparisonUtility.IgnoreCaseContains(fieldValues, "first");
            var result2 = ComparisonUtility.IgnoreCaseContains(fieldValues, "SECOND");
            var result3 = ComparisonUtility.IgnoreCaseContains(fieldValues, "ThirD");
            var result4 = ComparisonUtility.IgnoreCaseContains(fieldValues, null);

            // Assert
            Assert.False(result1);
            Assert.False(result2);
            Assert.False(result3);
            Assert.False(result4);
        }

        [Fact]
        public void IgnoreCaseContains_WhenStringContains_ShouldReturnTrue()
        {
            // Arrange
            var stringItems = new List<string>()
            {
                "Item1",
                "item2",
                "ITEM3",
                "itEM4"
            };

            // Act
            var item1Result = ComparisonUtility.IgnoreCaseContains(stringItems.First(), "item");
            var item2Result = ComparisonUtility.IgnoreCaseContains(stringItems.Last(), "item");

            // Assert
            Assert.True(item1Result);
            Assert.True(item2Result);
        }

        [Fact]
        public void IgnoreCaseContains_WhenStringNotContains_ShouldReturnFalse()
        {
            // Arrange
            var stringItems = new List<string>()
            {
                "Item1",
                "item2",
                "ITEM3",
                "itEM4"
            };

            // Act
            var item1Result = ComparisonUtility.IgnoreCaseContains(stringItems.First(), "item333");
            var item2Result = ComparisonUtility.IgnoreCaseContains(stringItems.Last(), "item444");

            // Assert
            Assert.False(item1Result);
            Assert.False(item2Result);
        }

        [Fact]
        public void IgnoreCaseEquals_WhenEqual_ShouldReturnTrue()
        {
            // Arrange
            var firstItems = new List<string>()
            {
                "Item1",
                "item1",
            };
            var secondItems = new List<string>()
            {
                "ITEM2",
                "itEM2",
            };
            var thirdItems = new List<string>()
            {
                "item3",
                "itEM3",
            };

            // Act
            var item1Result = ComparisonUtility.IgnoreCaseEquals(firstItems.First(), firstItems.Last());
            var item2Result = ComparisonUtility.IgnoreCaseEquals(secondItems.First(), secondItems.Last());
            var item3Result = ComparisonUtility.IgnoreCaseEquals(thirdItems.First(), thirdItems.Last());

            // Assert
            Assert.True(item1Result);
            Assert.True(item2Result);
            Assert.True(item3Result);
        }

        [Fact]
        public void IgnoreCaseEquals_WhenNotEqual_ShouldReturnFalse()
        {
            // Arrange
            var firstItems = new List<string>()
            {
                "Item",
                "item1",
            };
            var secondItems = new List<string>()
            {
                "ITEM",
                "itEM2",
            };
            var thirdItems = new List<string>()
            {
                "item3",
                "itEM",
            };

            // Act
            var item1Result = ComparisonUtility.IgnoreCaseEquals(firstItems.First(), firstItems.Last());
            var item2Result = ComparisonUtility.IgnoreCaseEquals(secondItems.First(), secondItems.Last());
            var item3Result = ComparisonUtility.IgnoreCaseEquals(thirdItems.First(), thirdItems.Last());
            var item4Result = ComparisonUtility.IgnoreCaseEquals(thirdItems.First(), null);

            // Assert
            Assert.False(item1Result);
            Assert.False(item2Result);
            Assert.False(item3Result);
            Assert.False(item4Result);
        }
    }
}
