using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Coengineer.Portal.Models;
using Coengineer.Portal.Shared.Helper;

namespace Coengineer.Portal.Service
{
    public class TimesheetService : ITimesheetService
    {
        public async Task<IEnumerable<TimesheetDto>> GetTimesheets()
        {
            HttpClient client = new HttpClient();

            client.BaseAddress = new Uri("http://localhost:6001/");
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var guid = Guid.NewGuid();
            var response = await client.GetAsync($"timesheets/{ guid }");
            if (!response.IsSuccessStatusCode)
                throw new Exception("Unsuccessful");

            var data = await response.Content.ReadAsAsync<IEnumerable<TimesheetDto>>();

            return data;
        }
    }
}
