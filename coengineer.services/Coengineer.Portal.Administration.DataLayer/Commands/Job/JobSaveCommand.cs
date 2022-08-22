using System;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Administration.DataLayer
{
    public interface IJobSaveCommand : 
        IDbCommand2<JobSaveCommandModel, JobDto> { }

    public class JobSaveCommand : 
        DbCommandBase2<JobSaveCommandModel, JobDto>,
        IJobSaveCommand
    {
        private Job _job;

        public JobSaveCommand(
            AdministrationDbContext dbContext)
            : base(dbContext, dbContext.UserContext)
        { }

        protected override async Task BuildCommandAsync()
        {
            _job ??= new Job();

            // TODO(apascual): As of now we want to delete all associated
            // task for specific job, however, in the future we may want to consider
            // updating the task and notify the changes to client side, in that case
            // we want to iterate to update individual data for the task.
            if (!_job.Tasks.IsNullOrEmpty())
                await Task.Run(() => { DbContext.RemoveRange(_job.Tasks); });

            _job.Title = _cmd.JobSave.Title;
            _job.Description = _cmd.JobSave.Description;
            _job.Information = _cmd.JobSave.Information;
            _job.Type = _cmd.JobSave.Type;
            _job.Status = _cmd.JobSave.Status;
            _job.ReferenceObject = _cmd.JobSave.ReferenceObject;
            _job.StartDate = _cmd.JobSave.StartDate ?? default;
            _job.EndDate = _cmd.JobSave.EndDate;
            _job.CompanyId = _cmd.JobSave.CompanyId;
            _job.CreatorId = _cmd.JobSave.CreatorId;
            _job.CreatedBy = _cmd.JobSave.CreatedBy;
            _job.Tasks =  _cmd.JobSave.Tasks?
                .Select(task => JobMapping.MapToJobTaskEntity(task))
                .ToList();

            if (_job.Id != Guid.Empty)
                await Task.Run(() => { DbContext.Update(_job); });
            else
                await Task.Run(() => { DbContext.AddAsync(_job); });

            _result = JobMapping.MapToJobDto(_job);
        }

        protected override bool ValidateModel()
        {
            var context = (DbContext as AdministrationDbContext);
            if (_cmd.JobId.HasValue)
                _job = context.Jobs
                    .SingleOrDefault(job => job.Id == _cmd.JobId.Value);

            return true;
        }
    }

    public class JobSaveCommandModel
    {
        public Guid? JobId { get; set; }
        public JobSaveDto JobSave { get; set; }
    }
}