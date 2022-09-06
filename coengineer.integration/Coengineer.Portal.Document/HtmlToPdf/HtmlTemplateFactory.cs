using System.Collections.Generic;
using System.IO;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Document
{
    internal class HtmlTemplateFactory : HtmlTemplateEntityCreator
    {
        private readonly List<string> _templates;
        private readonly Dictionary<EntityType, string> _templateEntities;

        private HtmlTemplateFactory()
        {
            _templates = new List<string>(GetType().Assembly.GetManifestResourceNames());
            _templateEntities = new Dictionary<EntityType, string>()
            {
                { EntityType.Procurement, GetResourceNameByFileName("procurement.html") },
                { EntityType.Invoice, GetResourceNameByFileName("invoice.html") },
            };
        }

        public static HtmlTemplateEntityCreator InitializeFactories() => new HtmlTemplateFactory();

        public override Stream GetTemplateFromStream(EntityType type)
        {
            var isObtained = _templateEntities.TryGetValue(type, out var template);
            if (!isObtained) throw new KeyNotFoundException();
            return GetType().Assembly.GetManifestResourceStream(template);
        }

        private string GetResourceNameByFileName(string fileName)
        {
            return _templates?.Find(template => template.Contains(fileName));
        }
    }
}
