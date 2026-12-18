using LibraryManagement.IntegrationTests.Utils;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace LibrayManagement.IntegrationTests
{
    [TestFixture]
    internal class AuthorizationTests : IntegrationTestsBase
    {
        protected override string DatabaseName => nameof(AuthorizationTests);


        [Test]
        public async Task Create_ShouldReturnForbidden_WhenAuthenticatedAsMember()
        {

            const string MemberEmail = "member@test.com";
            const string Password = "Pwd123!";
            var member = await TestDataFactory.CreateMemberAsync(email: MemberEmail, password: Password);
            var memberClient = await CreateAuthenticatedClientAsync(MemberEmail, Password);

            var response = await memberClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Post, BaseUrl));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        }


        [TestCase(1, "api/categories")]
        [TestCase(2, "api/categories/1")]
        public async Task ProtectedEndpoint_ShouldReturnUnauthorized_WhenNotAuthenticated(
            int a, string url)
        {
            var client = Factory.CreateClient();

            var response = await client.SendAsync(
                new HttpRequestMessage(a == 1 ? HttpMethod.Post : HttpMethod.Put, url));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

    }
}
