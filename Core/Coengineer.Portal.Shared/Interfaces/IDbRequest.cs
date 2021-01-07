namespace Coengineer.Portal.Shared
{
    public interface IDbRequest<TCriteria>
    {
        IPaging Paging { get; set; }

        TCriteria Criteria { get; set; }

        // TODO(apascual): This should be readonly, remove the set once everything is working
        string QueryCriteria { get; set; }

        string ToParameterQueryString(string endpoint);

        string ToParameterQueryString();
    }
}
