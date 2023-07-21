namespace Coengineer.Portal.Administration.Domain
{
    public interface IReportTemplate<TTemplate>
    {
        void BuildFilterGroups();

        void BuildColumnGroups();

        void BuildRowGroups();

        TTemplate GetTemplate();
    }
}
