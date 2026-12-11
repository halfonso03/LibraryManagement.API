using LibraryManagement.API.DataAccess;
using LibraryManagement.API.DTOs.Categories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;

namespace LibrayManagement.IntegrationTests
{
    [TestFixture]
    public class CategoriesTests
    {

        private WebApplicationFactory<Program> _factory;
        private HttpClient _client;
        private const string BaseUrl = "/api/categories";


        [OneTimeSetUp]
        public void Setup()
        {
            _factory = new WebApplicationFactory<Program>() .
                WithWebHostBuilder(builder =>
                {
                    builder.UseEnvironment("Testing");
                    builder.ConfigureServices(services =>
                    {
                        services.RemoveAll(typeof(IDbContextOptionsConfiguration<LibraryDbContext>));
                        services.RemoveAll(typeof(LibraryDbContext));
                        services.AddDbContext<LibraryDbContext>(options => options.UseInMemoryDatabase("CategoriesTests"));
                    });
                });

            _client = _factory.CreateClient();
        }

        [Test]
        public async Task Create_ShouldReturnCreated_WithCorrectData()
        {


            var createDto = new CreateCategoryDto { Name = "History" };

            var createResponse = await _client.PostAsJsonAsync(BaseUrl, createDto);
            var createdCategory = await createResponse.Content.ReadFromJsonAsync<ReadCategoryDto>();

            Assert.That(createResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));
            Assert.That(createdCategory, Is.Not.Null);
            Assert.That(createdCategory.Name, Is.EqualTo("History"));
            Assert.That(createdCategory.Id, Is.GreaterThan(0));

            Assert.That(createResponse.Headers.Location?.ToString(), Does.Contain($"{BaseUrl}/{createdCategory.Id}"));
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            _client.Dispose();
            _factory.Dispose();
        }
    }
}
