using Microsoft.AspNetCore.Http;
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
            return response.Headers.Location?.AbsolutePath;
        }

        public static async Task AssertThatValidationErrorsContain(this HttpResponseMessage response, string propertyName)
        {
            var validationProblem = await response.ReadPayloadAsync<HttpValidationProblemDetails>();

            Assert.That(validationProblem, Is.Not.Null);
            Assert.That(validationProblem!.Errors, Does.ContainKey(propertyName));
        }

        public static async Task AssertThatProblemDetailsContains(this HttpResponseMessage response, string message)
        {
            var problemDetails = await response.ReadPayloadAsync<ProblemDetails>();

            Assert.That(problemDetails!.Detail, Is.Not.Null);
            Assert.That(problemDetails!.Detail, Does.Contain(message));
        }

        public static string? GetHeaderValue(this HttpResponseMessage response, string key)
        {
            return response.Headers.GetValues(key).First();
        }

    }
}
