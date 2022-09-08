using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Coengineer.Portal.Document
{
    public class DocumentOperation : IDocumentOperation
    {
        private readonly ILogger<DocumentOperation> _logger;

        public DocumentOperation(
            ILogger<DocumentOperation> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<Stream> GetHtmlTemplate(EntityType entityType)
        {
            try
            {
                return await Task.Run(() => HtmlTemplateFactory
                    .InitializeFactories()
                    .GetTemplateFromStream(entityType));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unable to get the html template: {ex.Message}");
                return null;
            }
        }
    }
}
