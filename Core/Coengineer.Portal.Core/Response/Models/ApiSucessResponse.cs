namespace Coengineer.Portal.Core
{
    public abstract class ApiSucessResponse<TData>
    {
        public int StatusCode { get; set; }

        public TData Data { get; set; }

        public object Error { get; set; } = null;
    }
}
