using System;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using RestSharp;

namespace Coengineer.Portal.Shared.Helper
{
    public class WebAPIHelper
    {
        public static T PostRestJson<T>(string baseUrl, string route, object jsonObject = null, Dictionary<string, string> additionalHeaders = null, int timeoutInSeconds = 0)
        {
            var request = new RestRequest(route, Method.POST);
            request.AddHeader("Content-Type", "application/json");
            if (jsonObject != null)
                request.AddJsonBody(jsonObject);

            if (additionalHeaders != null)
            {
                foreach (var header in additionalHeaders)
                    request.AddHeader(header.Key, header.Value);
            }

            var client = new RestClient(baseUrl);

            if (timeoutInSeconds > 0)
                client.Timeout = timeoutInSeconds * 1000;
            var task = client.ExecuteAsync<T>(request);
            task.Wait();

            IRestResponse<T> response = null;

            response = task.Result;

            if (response.StatusCode != HttpStatusCode.OK)
            {
                if (response.ErrorException != null)
                    throw response.ErrorException;
                else
                    throw new Exception(response.StatusDescription);
            }

            if (response.Data == null && !string.IsNullOrWhiteSpace(response.Content))
            {
                response.Data = JsonSerializer.Deserialize<T>(response.Content);
            }

            return response.Data;
        }
    }
}
