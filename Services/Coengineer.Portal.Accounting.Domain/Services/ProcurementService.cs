using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Coengineer.Portal.Core;
using Coengineer.Portal.Core.Properties;
using Coengineer.Portal.Models;
using Coengineer.Portal.Accounting.DataLayer;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.Accounting.Domain
{
    public class ProcurementService
        : EntityServiceBase<AccountingDbContext>, IProcurementService
    {
        public ProcurementService(
            AccountingDbContext context,
            IMapper mapper)
            : base(context, context.UserContext, mapper)
        {
        }

        public async Task<Response<List<ProcurementDto>>> GetProcurementsAsync(Request<ProcurementsCriteria> request)
        {
            var queryRequest = new GetProcurementsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<List<ProcurementDto>>.DatabaseRequestError(queryResult.ErrorMessage);

            var mappedEntity = Mapper.Map<List<ProcurementDto>>(queryResult.Data);
            return Response<List<ProcurementDto>>.Success(mappedEntity);
        }

        public async Task<Response<ProcurementDto>> GetProcurementAsync(Guid id)
        {
            var criteria = new ProcurementsCriteria()
            {
                Id = id,
                IncludeDetails = true,
            };
            var queryRequest = new GetProcurementsQuery(DbContext, new Request<ProcurementsCriteria>(criteria));
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
                return Response<ProcurementDto>.DatabaseRequestError(queryResult.ErrorMessage);
            

            var mappedEntities = Mapper.Map<ProcurementDto>(queryResult.Data.FirstOrDefault());
            return Response<ProcurementDto>.Success(mappedEntities, queryResult.TotalCount);
        }

        public async Task<Response<ProcurementDto>> CreateProcurementAsync(ProcurementCreateDto createPayload)
        {
            var validationErrors = ValidateProperties(createPayload);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProcurementDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));

            var entity = Mapper.Map<Procurement>(createPayload);

            var request = new CreateEntitiesCommand<Procurement>(DbContext, entity);
            var response = await request.ExecuteAsync();
            if (response.Failed)
                return Response<ProcurementDto>.DatabaseRequestError(response.ErrorMessage);

            var record = response.Data.FirstOrDefault();

            var mappedEntity = Mapper.Map<ProcurementDto>(record);
            return Response<ProcurementDto>.Success(mappedEntity);
        }

        public async Task<Response<ProcurementDto>> UpdateProcurementAsync(
            Guid id,
            ProcurementUpdateDto updatePayload)
        {
            var validationErrors = ValidateProperties(updatePayload);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProcurementDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));

            var request = new Request<ProcurementsCriteria>(
                new ProcurementsCriteria() { Id = id });

            var queryRequest = new GetProcurementsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<ProcurementDto>.DatabaseRequestError(queryResult.ErrorMessage);

            if (queryResult.Data.IsNullOrEmpty())
                return Response<ProcurementDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, id));
            

            var procurement = queryResult.Data.FirstOrDefault();
            Mapper.Map(updatePayload, procurement);

            var updateRequest = new UpdateEntitiesCommand<Procurement>(DbContext, procurement);
            var response = await updateRequest.ExecuteAsync();
            if (response.Failed)
                return Response<ProcurementDto>.DatabaseRequestError(response.ErrorMessage);

            var record = response.Data.FirstOrDefault();

            var mappedEntity = Mapper.Map<ProcurementDto>(record);
            return Response<ProcurementDto>.Success(mappedEntity);
        }

        public async Task<Response<List<ProcurementItemDto>>> GetProcurementItemsAsync(Guid procurementId)
        {
            var criteria = new ProcurementItemsCriteria()
            {
                ProcurementId = procurementId,
            };

            var queryRequest = new GetProcurementItemsQuery(DbContext,
                new Request<ProcurementItemsCriteria>(criteria));
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<List<ProcurementItemDto>>.DatabaseRequestError(queryResult.ErrorMessage);

            var mappedEntities = Mapper.Map<List<ProcurementItemDto>>(queryResult.Data);
            return Response<List<ProcurementItemDto>>.Success(mappedEntities, queryResult.TotalCount);
        }

        public async Task<Response<ProcurementItemDto>> GetProcurementItemAsync(Guid procurementId, Guid itemId)
        {
            var criteria = new ProcurementItemsCriteria()
            {
                ProcurementId = procurementId,
                Id = itemId,
            };

            var queryRequest = new GetProcurementItemsQuery(DbContext,
                new Request<ProcurementItemsCriteria>(criteria));
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed || queryResult.Data.IsNullOrEmpty())
                return Response<ProcurementItemDto>.DatabaseRequestError(queryResult.ErrorMessage);

            var mappedEntities = Mapper.Map<ProcurementItemDto>(queryResult.Data.FirstOrDefault());
            return Response<ProcurementItemDto>.Success(mappedEntities, queryResult.TotalCount);
        }

        public async Task<Response<ProcurementItemDto>> CreateProcurementItemAsync(
            Guid procurementId,
            ProcurementItemCreateDto payload)
        {
            payload.ProcurementId = procurementId;

            var validationErrors = ValidateProperties(payload);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProcurementItemDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));

            var entity = Mapper.Map<ProcurementItem>(payload);

            var request = new CreateEntitiesCommand<ProcurementItem>(DbContext, entity);
            var response = await request.ExecuteAsync();
            if (response.Failed)
                return Response<ProcurementItemDto>.DatabaseRequestError(response.ErrorMessage);

            var record = response.Data.FirstOrDefault();

            var mappedEntity = Mapper.Map<ProcurementItemDto>(record);
            return Response<ProcurementItemDto>.Success(mappedEntity);
        }

        public async Task<Response<ProcurementItemDto>> UpdateProcurementItemAsync(
            Guid procurementId,
            Guid itemId,
            ProcurementItemUpdateDto payload)
        {
            var validationErrors = ValidateProperties(payload);
            if (!validationErrors.IsNullOrEmpty())
                return Response<ProcurementItemDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.UnprocessableEntityError));

            var request = new Request<ProcurementItemsCriteria>(
                new ProcurementItemsCriteria() { ProcurementId = procurementId, Id = itemId });

            var queryRequest = new GetProcurementItemsQuery(DbContext, request);
            var queryResult = await queryRequest.ExecuteQueryAsync();
            if (queryResult.Failed)
                return Response<ProcurementItemDto>.DatabaseRequestError(queryResult.ErrorMessage);

            if (queryResult.Data.IsNullOrEmpty())
                return Response<ProcurementItemDto>.UnprocessableEntityError(
                    Resource.GetString(CoreResource.EntityNotFound, itemId));

            var procurementDetails = queryResult.Data.FirstOrDefault();
            Mapper.Map(payload, procurementDetails);

            var updateRequest = new UpdateEntitiesCommand<ProcurementItem>(DbContext, procurementDetails);
            var response = await updateRequest.ExecuteAsync();
            if (response.Failed)
                return Response<ProcurementItemDto>.DatabaseRequestError(response.ErrorMessage);

            var record = response.Data.FirstOrDefault();

            var mappedEntity = Mapper.Map<ProcurementItemDto>(record);
            return Response<ProcurementItemDto>.Success(mappedEntity);
        }
    }
}
