namespace Coengineer.Portal.Shared
{
    public interface IDbRequest<TCriteria>
    {
        IPaging Paging { get; set; }

        TCriteria Criteria { get; set; }

        string QueryCriteria { get; set; }

        string ToParameterQueryString(string endpoint);

        string ToParameterQueryString();
    }
}
