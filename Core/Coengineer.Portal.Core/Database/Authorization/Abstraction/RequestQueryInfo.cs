namespace Coengineer.Portal.Core
{
    public class RequestQueryInfo<TData>
    {
        public TData Data { get; set; }

        public int TotalCount { get; set; } = 0;

        public RequestQueryInfo(TData data, int totalCount)
        {
            Data = data;
            TotalCount = totalCount;
        }
    }
}
