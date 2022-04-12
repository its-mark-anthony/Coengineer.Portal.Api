using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Core
{
    public interface IDbCommand2 { }

    public interface IDbCommand2<TCommand> : IDbCommand2<TCommand, TCommand> { }

    public interface IDbCommand2<TCommand, TResult> : IDbCommand2
    {
        Task<IDbCommand2<TCommand, TResult>> ExecuteAsync(TCommand command);
        TResult GetResult();
    }

    public abstract class DbCommandBase2<TCommand> : DbCommandBase2<TCommand, TCommand>
    {
        public DbCommandBase2(
            DbContextBase dbContext,
            IUserContext userContext)
            : base(dbContext, userContext)
        { }
    }

    public abstract class DbCommandBase2<TCommand, TResult> : IDbCommand2<TCommand, TResult>
    {
        protected DbContextBase DbContext { get; private set; }
        protected IUserContext UserContext { get; private set; }

        protected TCommand _cmd;
        protected TResult _result;
        protected List<string> _errorMessages = new();

        public DbCommandBase2(
            DbContextBase dbContext,
            IUserContext userContext)
        {
            DbContext = dbContext;
            UserContext = userContext;
            _result = Activator.CreateInstance<TResult>();
        }

        protected abstract Task BuildCommandAsync();
        protected abstract bool ValidateModel();

        public async Task<IDbCommand2<TCommand, TResult>> ExecuteAsync(TCommand cmd)
        {
            _cmd = cmd;

            if (ValidateModel())
            {
                await BuildCommandAsync();
                await DbContext.SaveChangesAsync();
            }
            else
            {
                if (_errorMessages.Any())
                    throw new DatabaseAccessException(
                        CommandStatus.ValidationFailed,
                        _errorMessages.FirstOrDefault());

                var genericError = _cmd != null ?
                    @$"Error while mapping and validating model { _cmd.GetType() }" :
                    "Validation failed due to 'null' command";
                _errorMessages.Add(genericError);

                throw new DatabaseAccessException(
                    CommandStatus.ValidationFailed,
                    genericError);
            }

            return this;
        }

        public TResult GetResult() => _result;
    }
}
