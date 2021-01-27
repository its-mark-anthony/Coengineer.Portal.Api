using System.Diagnostics;
using System.Threading;
using Coengineer.Portal.Shared;
using Xunit;

namespace Coengineer.Portal.Core.UnitTest.Extensions
{
    public class StopwatchExtensionTest
    {
        [Fact]
        public void GetLapsedTime_WhenProcessNotProvidedAndNotStart_ShouldReturnZeroElapseOnly()
        {
            // Arrange
            var stopWatch = new Stopwatch();

            // Act
            var elapsed = stopWatch.GetLapsedTime();

            // Assert
            Assert.Contains("00:00", elapsed);
        }

        [Fact]
        public void GetLapsedTime_WhenProcessProvidedAndNotStart_ShouldReturnZeroElapseWithProcessName()
        {
            // Arrange
            var stopWatch = new Stopwatch();

            // Act
            var elapsed = stopWatch.GetLapsedTime("ProcessName");

            // Assert
            Assert.Contains("00:00", elapsed);
            Assert.Contains("ProcessName", elapsed);
        }

        [Fact]
        public void GetLapsedTime_WhenProcessNotProvidedAndStarted_ShouldReturnElapseOnly()
        {
            // Arrange
            var stopWatch = new Stopwatch();

            // Act
            stopWatch.Start();
            Thread.Sleep(1000);
            var elapsed = stopWatch.GetLapsedTime();
            stopWatch.Stop();

            // Assert
            // Assert
            Assert.Contains("00:01", elapsed);
        }

        [Fact]
        public void GetLapsedTime_WhenProcessProvidedAndStarted_ShouldReturnElapseWithProcessName()
        {
            // Arrange
            var stopWatch = new Stopwatch();

            // Act
            stopWatch.Start();
            Thread.Sleep(1000);
            var elapsed = stopWatch.GetLapsedTime("ProcessName");
            stopWatch.Stop();

            // Assert
            // Assert
            Assert.Contains("00:01", elapsed);
            Assert.Contains("ProcessName", elapsed);
        }
    }
}
