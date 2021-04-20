using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Coengineer.Portal.Core;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared;

namespace Coengineer.Portal.ApiClient
{
    public class UserOptions : OptionsBase<UserDto>
    {
        private readonly IApiUserService _apiUserService;

        public UserOptions(IApiUserService apiUserService)
        {
            _apiUserService = apiUserService;
        }

        protected override async Task<IEnumerable<OptionItemDto>> GetEntityFilterOptionsAsync(string fieldName, Type reportType)
        {
            if (fieldName.Equals("userName"))
            {
                return RecordsCache
                    .Select(user => new OptionItemDto() {
                        Text = $"{ user.LastName }, { user.FirstName }{ (string.IsNullOrWhiteSpace(user.MiddleName) ? "" : $" { user.MiddleName }") }",
                        Value = user.Id.ToString()
                    });
            }
            return await RetrieveFilterOptionAsync(fieldName, reportType);
        }

        protected override async Task<IEnumerable<UserDto>> GetEntitiesAsync()
        {
            var usersResponse = await _apiUserService.SearchEntitiesAsync(
                new UsersCriteria(), 
                new Paging(),
                ApiRequester.Admin);
            if (!usersResponse.IsSuccessful || usersResponse.Data.IsNullOrEmpty())
                return new List<UserDto>();
            return  usersResponse.Data;
        }
    }
}
