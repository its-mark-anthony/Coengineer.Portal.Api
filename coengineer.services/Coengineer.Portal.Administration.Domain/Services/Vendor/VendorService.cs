using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class VendorService
        : EntityServiceBase<AdministrationDbContext>, IVendorService
    {

        public VendorService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<VendorService> logger)
            : base(context, context.UserContext, mapper, logger)
        {
        }

        public async Task<Response<IdResponseDto>> PatchVendorAsync(Guid id, VendorPatchDto patch)
        {
            try
            {
                var validationErrors = ValidateProperties(patch);
                if (!validationErrors.IsNullOrEmpty())
                    return Response<IdResponseDto>.UnprocessableEntityError(
                        Resource.GetString(CoreResource.UnprocessableEntityError));

                return await ApplyPatchAsync<Vendor>(id, patch);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex.Message);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while patching invoice with id: {id}.");
            }
        }
    }
}
