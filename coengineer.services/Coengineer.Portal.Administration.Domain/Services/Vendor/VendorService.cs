using AutoMapper;
using Coengineer.Portal.Administration.DataLayer;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Coengineer.Portal.Administration.Domain
{
    public class VendorService
        : EntityServiceBase<AdministrationDbContext>, IVendorService
    {
        private readonly IVendorQuery _vendorQuery;
        private readonly IVendorCreateCommand createCommand;

        public VendorService(
            AdministrationDbContext context,
            IMapper mapper,
            ILogger<VendorService> logger,

            IVendorQuery vendorQuery,

            IVendorCreateCommand createCommand)
            : base(context, context.UserContext, mapper, logger)
        {
            _vendorQuery = vendorQuery;
            this.createCommand = createCommand;
        }

        public async Task<Response<List<VendorDto>>> GetVendorsAsync(VendorCriteriaDto criteria)
        {
            try
            {
                var listingCriteria = Mapper.Map<VendorQueryCriteria>(criteria);
                var vendors = await _vendorQuery
                    .GetQuery(listingCriteria)
                    .ToListAsync();
                var totalCount = _vendorQuery.GetTotalCount();

                return Response<List<VendorDto>>.Success(vendors, totalCount);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while retrieving vendors.");
                return Response<List<VendorDto>>.BadRequestError(
                    $"Error while retrieving vendors.");
            }
        }

        public async Task<Response<VendorDto>> GetVendorAsync(Guid id)
        {
            try
            {
                var vendor = await _vendorQuery
                    .GetQuery(new VendorQueryCriteria() { Id = id })
                    .FirstOrDefaultAsync();
                if (vendor == null)
                {
                    return Response<VendorDto>.NotFoundError($"Vendor with id {id} does not exist.");
                }

                return Response<VendorDto>.Success(vendor);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error while retrieving vendor with id {id}.", id);
                return Response<VendorDto>.BadRequestError(
                    $"Error while retrieving vendor with id {id}.");
            }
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
                Logger.LogError(ex, "Error while patching invoice with id: {id}.", id);
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while patching invoice with id: {id}.");
            }
        }

        public async Task<Response<IdResponseDto>> CreateVendorAsync(VendorCreateDto payload)
        {
            try
            {
                var commandModel = Mapper.Map<VendorCreateCommandModel>(payload);
                await createCommand.ExecuteAsync(commandModel);

                var entityResult = createCommand.GetResult();

                return Response<IdResponseDto>.Success(new IdResponseDto() { Id = entityResult.Id });
            }
            catch (DatabaseAccessException dbError)
            {
                Logger.LogError(dbError.ErrorMessage);
                return Response<IdResponseDto>.UnprocessableEntityError(dbError.ErrorMessage);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error while creating vendor.");
                return Response<IdResponseDto>.BadRequestError(
                    $"Error while creating vendor.");
            }
        }
    }
}
