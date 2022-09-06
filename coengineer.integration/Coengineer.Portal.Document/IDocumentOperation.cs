using Coengineer.Portal.Shared;
using System.IO;
using System.Threading.Tasks;

namespace Coengineer.Portal.Document
{
    public interface IDocumentOperation
    {
        Task<Stream> GetHtmlTemplate(EntityType entityType);
    }
}