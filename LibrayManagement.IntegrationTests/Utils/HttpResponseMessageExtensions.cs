using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace LibrayManagement.IntegrationTests.Utils
{
    public static class HttpResponseMessageExtensions
    {
        public static async Task EnsureSuccessStatusCodeWithDetailsAsync(this HttpResponseMessage httpResponseMessage)
        {
            if (!httpResponseMessage.IsSuccessStatusCode)
            {
                var content = await httpResponseMessage.Content.ReadAsStringAsync();
                Assert.Fail($"Request failed with status {httpResponseMessage.StatusCode}: {content}");
            }
        }

        public static async Task<T?> ReadPayloadAsync<T>(this HttpResponseMessage httpResponseMessage)
        {
            return await httpResponseMessage.Content.ReadFromJsonAsync<T>();
        }

        public static string? GetLocation(this HttpResponseMessage response)
        {
            return response.Headers.Location?.ToString();
        }

        public static async Task AssertThatProblemDetailsContains(this HttpResponseMessage response, string message)
        {
            var problemDetails = await response.ReadPayloadAsync<ProblemDetails>();

            Assert.That(problemDetails!.Detail, Is.Not.Null);
            Assert.That(problemDetails!.Detail, Does.Contain(message));
        }

    }
}
