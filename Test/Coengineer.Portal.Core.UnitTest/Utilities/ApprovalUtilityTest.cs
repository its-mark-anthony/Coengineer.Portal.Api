using System;
using System.Collections.Generic;
using System.Text;
using Coengineer.Portal.Models;
using Xunit;

namespace Coengineer.Portal.Core.UnitTest.Utilities
{
    public class ApprovalUtilityTest
    {
        [Fact]
        public void GetNextApprover_UnregisteredUser_ShouldReturnBlank()
        {
            // Arrange
            var userId = new Guid("12345678-1234-1234-1234-123456789012");
            var approvalSequenceNumber = 1;
            var approvalPathSummaries = PrepareApprovalPathSummaries();

            // Act
            var approver = ApprovalUtility.GetNextApprover(
                approvalSequenceNumber,
                userId,
                approvalPathSummaries);

            // Assert
            Assert.Equal(Guid.Empty, approver.Id);
            Assert.Equal(string.Empty, approver.Name);
        }

        [Fact]
        public void GetNextApprover_ZeroSequencial_ShouldReturnBlank()
        {
            // Arrange
            var userId = new Guid("f5e2c89e-b69a-4e50-b0a1-bd5a38a02733");
            var approvalSequenceNumber = 0;
            var approvalPathSummaries = PrepareApprovalPathSummaries();

            // Act
            var approver = ApprovalUtility.GetNextApprover(
                approvalSequenceNumber,
                userId,
                approvalPathSummaries);

            // Assert
            Assert.Equal(Guid.Empty, approver.Id);
            Assert.Equal(string.Empty, approver.Name);
        }

        [Fact]
        public void GetNextApprover_CorrectData_ShouldReturnApproverName()
        {
            // Arrange
            var userId = new Guid("f5e2c89e-b69a-4e50-b0a1-bd5a38a02733");
            var approvalSequenceNumber = 1;
            var approvalPathSummaries = PrepareApprovalPathSummaries();

            // Act
            var approver = ApprovalUtility.GetNextApprover(
                approvalSequenceNumber,
                userId,
                approvalPathSummaries);

            // Assert
            Assert.Equal("Matthew Bradley", approver.Name);
        }

        private IEnumerable<ApprovalPathSummaryDto> PrepareApprovalPathSummaries()
        {
            var approvalPathSummaries = new List<ApprovalPathSummaryDto>();

            approvalPathSummaries.Add(new ApprovalPathSummaryDto()
            {
                ApprovalOrderNumber = 1,
                UserIds = new List<Guid>()
                {
                    new Guid("f5e2c89e-b69a-4e50-b0a1-bd5a38a02733"),
                    new Guid("ffe16997-f4d8-4f7c-b162-32f80453c72d"),
                    new Guid("7183a74b-c95c-43b9-93de-aa093fca89bb"),
                    new Guid("6a0b77c1-fb89-4ad5-9cac-a60988ae1ce2"),
                    new Guid("3ed04e64-d276-4b72-930b-b97ab918a8ad")
                },
                ApprovalPaths = new List<ApprovalPathItemDto>()
                {
                    new ApprovalPathItemDto() {
                        ApprovalOrderNumber = 1,
                        Approver = new ApproverDto()
                        {
                            User = new UserDto()
                            {
                                FirstName = "Matthew",
                                LastName = "Bradley"
                            }
                        }
                    },
                    new ApprovalPathItemDto() {
                        ApprovalOrderNumber = 2,
                        Approver = new ApproverDto()
                        {
                            User = new UserDto()
                            {
                                FirstName = "Alexander",
                                LastName = "Co"
                            }
                        }
                    },
                    new ApprovalPathItemDto() {
                        ApprovalOrderNumber = 1,
                        Approver = new ApproverDto()
                        {
                            User = new UserDto()
                            {
                                FirstName = "Wesley",
                                LastName = "Hess"
                            }
                        }
                    },
                }
            });

            return approvalPathSummaries;
        }
    }
}
