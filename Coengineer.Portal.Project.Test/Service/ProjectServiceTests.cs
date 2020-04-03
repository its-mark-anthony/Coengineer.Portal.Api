using System;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Project.DataLayer;
using Coengineer.Portal.Project.Service;
using Coengineer.Portal.Shared;
using Coengineer.Portal.Shared.Extentions;
using LightInject;
//using Moq;
using NodaTime;
using Xunit;

namespace Coengineer.Portal.Project.Test
{
    public class ProjectServiceTests
    {
        private readonly IMapper _mapper;
        private readonly IProjectService _projectService;

        //[SetUp] TODO: Setup in xUnit?
        public ProjectServiceTests()
        {
            var container = new ServiceContainer();
            container.RegisterFrom<CompositionRoot>();

            _mapper = container.GetInstance<IMapper>();
        }

        [Fact]
        public void RetrieveFromDb_RetrieveById()
        {
            // Arrange
            var oldId = Guid.NewGuid();         // TODO (jeddsigua): Exisitng IDYep
            //var projectSvc = new Mock<IProjectService>();

            // Act
            var project = _projectService.GetProject(oldId);
            //var project = projectSvc.Setup(a => a.GetProject(oldId))
            //    .ReturnsAsync(
            //        new ServiceEntityResponse<ProjectDetailsDto>(ResponseStatusCode.Ok, new ProjectDetailsDto() {
            //            Id = oldId,
            //        })
            //    );

            // Assert
            Assert.True(project.Result.IsSuccessful);
            Assert.True(project.Result.Data.Id == oldId);
        }

        [Fact]
        public void RetrieveFromDb_RetrieveByField()
        {
            // TODO (jeddsigua): Is this necessary?
            // Arrange
            // Act
            // Assert
        }

        [Fact]
        public void SaveToDb_CreateNew()
        {
            // Arrange
            var project = new ProjectCreateDto()
            {
                ProjectName = "Coengineer",
                StartDate = new LocalDateTime(2020, 1, 1, 8, 0, 0, 0),
                EndDate = new LocalDateTime(2022, 1, 1, 8, 0, 0, 0),
                Status = ProjectStatusCode.InProgress,
                Client = Guid.NewGuid(),
                Program = Guid.NewGuid(),
                BillingType = ProjectBillingType.NonBillable,
                BillingRate = BillingRateCode.Hourly,
                TimeExpense = ProjectTimeExpenseCode.BillableAndNonBillable,
                TotalContractValue = 13500,

                CreatedOn = DateTime.UtcNow.GetDateTime(),
                CreatedBy = "Admin",
                CreatorId = new Guid(),
            };

            //// Act
            //var createdProject = _projectService.CreateProject(project);

            //// Assert
            //Assert.True(createdProject.Result.IsSuccessful);
            //Assert.True(createdProject.Result.Data.Id != Guid.Empty);
        }

        [Fact]
        public void SaveToDb_PersistChanges()
        {
            //// Arrange
            //var oldId = Guid.NewGuid();     // TODO (jedds): Exisitng ID;
            //var oldProject = _projectService.GetProject(oldId).Result.Data;
            //var projectForUpdate = _mapper.Map<ProjectUpdateDto>(oldProject);
            //projectForUpdate.Status = 2;

            //// Act
            //var ipdatedProject = _projectService.UpdateProject(oldId, projectForUpdate);

            //// Assert
            //Assert.True(ipdatedProject.Result.IsSuccessful);
            //Assert.True(ipdatedProject.Result.Data.Status != oldProject.Status);
        }

        [Fact]
        public void SaveToDb_DeletedDaily()
        {
            //// Arrange
            //var oldId = Guid.NewGuid();     // TODO (jedds): Existing ID

            //// Act
            //var deletedProject = _projectService.DeleteProject(oldId);

            //// Assert
            //Assert.True(deletedProject.Result.IsSuccessful);
            //Assert.True(deletedProject.Result.Data.IsDeleted);
        }
    }
}
