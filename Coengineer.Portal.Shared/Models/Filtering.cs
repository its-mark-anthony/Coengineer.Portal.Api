namespace Coengineer.Portal.Shared
{
    public class Filtering<TModel> : IFiltering<TModel>
    {
        public Filtering() { }

        public Filtering(string keyword, TModel fields)
        {
            Keyword = keyword;
            Fields = fields;
        }

        public string Keyword { get; set; }

        public string FieldsQuery { get; set; }

        public dynamic Fields { get; set; }
    }
}
