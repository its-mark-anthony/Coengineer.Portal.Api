using Coengineer.Portal.Shared;
using System.IO;

namespace Coengineer.Portal.Document
{
    internal abstract class HtmlTemplateEntityCreator
    {
        public abstract Stream GetTemplateFromStream(EntityType type);
    }
}