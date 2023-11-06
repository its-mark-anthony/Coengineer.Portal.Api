using Coengineer.Portal.Models;
using System.Linq;

namespace Coengineer.Portal.Administration.DataLayer
{
    public static class JobMapping
    {
        public static JobDto MapToJobDto(Job entity)
        {
            return entity == null ? null : new JobDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Description = entity.Description,
                Information = entity.Information,
                Type = entity.Type,
                Status = entity.Status,
                CompanyId = entity.CompanyId ?? System.Guid.Empty,
                //CompanyName = entity.Company?.Name,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                Tasks = entity.Tasks?.Select(task => MapToJobTaskDto(task)).ToList(),
                CreatedOn = entity.CreatedOn,
                CreatorId = entity.CreatorId,
                CreatedBy = entity.CreatedBy,
                UpdatedOn = entity.UpdatedOn,
                UpdaterId = entity.UpdaterId,
                UpdatedBy = entity.UpdatedBy
            };
        }

        public static JobTaskDto MapToJobTaskDto(JobTask entity)
        {
            return entity == null ? null : new JobTaskDto
            {
                Id = entity.Id,
                ResourceId = entity.ResourceId,
                ResourceObject = entity.ResourceObject,
                EctInSeconds = entity.EctInSeconds,
                Description = entity.Description,
                Information = entity.Information,
                Status = entity.Status,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate
            };
        }

        public static JobTask MapToJobTaskEntity(JobTaskSaveDto entity)
        {
            return entity == null ? null : new JobTask
            {
                Id = entity.Id ?? System.Guid.Empty,
                JobId = entity.JobId ?? System.Guid.Empty,
                ResourceId = entity.ResourceId,
                ResourceObject = entity.ResourceObject,
                EctInSeconds = entity.EctInSeconds,
                Description = entity.Description,
                Information = entity.Information,
                Status = entity.Status,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate ?? default
            };
        }
    }
}
