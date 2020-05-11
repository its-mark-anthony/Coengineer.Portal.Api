namespace Coengineer.Portal.Shared
{
    public interface IFiltering<TModel>
    {
        string Keyword { get; set; }

        string FieldsQuery { get; set; }

        dynamic Fields { get; set; }
    }
}
