namespace Coengineer.Portal.ApiClient
{
    public interface IReportTemplate<TTemplate>
    {
        void BuildFilterGroups();

        void BuildColumnGroups();

        void BuildRowGroups();

        TTemplate GetTemplate();
    }
}
