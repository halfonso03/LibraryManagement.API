using LibraryManagement.API.DataAccess;
using LibraryManagement.API.DTOs.Authors;
using LibraryManagement.API.DTOs.Books;
using LibraryManagement.API.DTOs.Categories;
using LibrayManagement.IntegrationTests.Utils;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Net.Http.Json;

namespace LibrayManagement.IntegrationTests
{
    [TestFixture]
    public class CategoriesTests
    {

        private WebApplicationFactory<Program> _factory;
        private HttpClient _client;
        private const string BaseUrl = "/api/categories";

        private const string CategoryNameHistory = "History";
        private const string CategoryNameBiography = "Biography";


        [OneTimeSetUp]
        public void Setup()
        {
            _factory = new WebApplicationFactory<Program>().
                WithWebHostBuilder(builder =>
                {
                    builder.UseEnvironment("Testing");
                    builder.ConfigureServices(services =>
                    {
                        services.RemoveAll<IDbContextOptionsConfiguration<LibraryDbContext>>();
                        services.RemoveAll<LibraryDbContext>();
                        services.AddDbContext<LibraryDbContext>(options => options.UseInMemoryDatabase("CategoriesTests"));
                    });
                });

            _client = _factory.CreateClient();
        }

        [SetUp]
        public async Task SetUp()
        {
            using var scope = _factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();

            await dbContext.Database.EnsureDeletedAsync();
            await dbContext.Database.EnsureCreatedAsync();
        }

        [Test]
        public async Task GetById_ShouldReturnCategory()
        {
            var createdCategory = await CreateAsync(
                 new CreateCategoryDto { Name = CategoryNameHistory });

            var getResponse = await GetByIdAsync(createdCategory!.Id);

            Assert.That(getResponse.IsSuccessStatusCode, Is.True);

            var fetchedCategory = await getResponse.Content.ReadFromJsonAsync<ReadCategoryDto>();

            Assert.That(fetchedCategory!.Name, Is.EqualTo(createdCategory.Name));
        }

        [Test]
        public async Task GetById_ShouldReturnNotFound_IfTheCategoryDoesNotExist()
        {
            var getResponse = await GetByIdAsync(999);

            Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            await AssertThatProblemDetailsContains(999.ToString(), getResponse);

        }


        [Test]
        public async Task GetAll_ShouldReturnAllCreatedCategories()
        {
            await CreateAsync(new CreateCategoryDto { Name = CategoryNameHistory});
            await CreateAsync(new CreateCategoryDto { Name = CategoryNameBiography });

            var response = await GetAllAsync();

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var categories = await ReadResponsePayloadAsync<List<ReadCategoryDto>>(response);
            Assert.That(categories, Is.Not.Null);
            Assert.That(categories.Select(x => x.Name), Is.EqualTo([CategoryNameBiography, CategoryNameHistory]));
        }


        [Test]
        public async Task GetAll_ShouldReturnEmptyCollection_WhenNoCategories()
        {

            var response = await GetAllAsync();

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var categories = await ReadResponsePayloadAsync<List<ReadCategoryDto>>(response);

            Assert.That(categories, Is.Not.Null);
            Assert.That(categories.Select(x => x.Name).Count, Is.EqualTo(0));
        }

        [Test]
        public async Task Create_ShouldReturnCreated_WithCorrectData()
        {
            var createDto = new CreateCategoryDto { Name = CategoryNameHistory };
            var createResponse = await PostAsync<CreateCategoryDto>(createDto);

            Assert.That(createResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            ReadCategoryDto? createdCategory = await ReadResponsePayloadAsync<ReadCategoryDto>(createResponse);

            Assert.That(createdCategory, Is.Not.Null);
            Assert.That(createdCategory.Name, Is.EqualTo(CategoryNameHistory));
            Assert.That(createdCategory.Id, Is.GreaterThan(0));
            Assert.That(GetLocationFrom(createResponse), Does.Contain($"{BaseUrl}/{createdCategory.Id}"));
        }

        [Test]
        public async Task Create_ShouldReturnConflict_WhenNameIsAlreadyTaken()
        {
            await CreateAsync(new CreateCategoryDto { Name = CategoryNameHistory });

            var createDto = new CreateCategoryDto { Name = CategoryNameHistory };
            var createResponse = await PostAsync(createDto);

            Assert.That(createResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.Conflict));

            await AssertThatProblemDetailsContains(CategoryNameHistory, createResponse);
        }


        [Test]
        public async Task Update_ShouldReturnUpdatedCategory()
        {
            var createdCategory = await CreateAsync(
                new CreateCategoryDto { Name = CategoryNameHistory });

            var updateDto = new UpdateCategoryDto { Name = CategoryNameBiography };
            var updateResponse = await PutAsync(updateDto, createdCategory!.Id);

            Assert.That(updateResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            var updatedCategory = await ReadResponsePayloadAsync<ReadCategoryDto>(updateResponse);

            Assert.That(updatedCategory!.Name, Is.EqualTo(CategoryNameBiography));
            Assert.That(createdCategory!.Id, Is.EqualTo(updatedCategory.Id));

        }

        [Test]
        public async Task Update_ShouldReturnNotFound_WhenNoCategoryWithTheGivenNameExists()
        {

            var nonexistantCategoryId = 99;
            var updateDto = new UpdateCategoryDto { Name = CategoryNameHistory };
            var updateResponse = await PutAsync(updateDto, nonexistantCategoryId);

            Assert.That(updateResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.NotFound));

            await AssertThatProblemDetailsContains(nonexistantCategoryId.ToString(), updateResponse);
        }


        [Test]
        public async Task Update_ShouldReturnConflict_WhenNewNameIsTaken()
        {
            var createCategory1 = await CreateAsync(
                new CreateCategoryDto { Name = CategoryNameHistory });
            var createCategory2 = await CreateAsync(
                new CreateCategoryDto { Name = CategoryNameBiography });


            var updateDto = new UpdateCategoryDto { Name = CategoryNameBiography };
            var updateResponse = await PutAsync(updateDto, createCategory1!.Id);

            Assert.That(updateResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));

            await AssertThatProblemDetailsContains(CategoryNameBiography, updateResponse);
        }

        [Test]
        public async Task Delete_ShouldReturnNoContent_AndRemoveCategory()
        {
            var createdCategory = await CreateAsync(
                new CreateCategoryDto { Name = CategoryNameHistory });

            var deleteResponse = await DeleteAsync(createdCategory.Id);

            Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));

            var getResponse = await GetByIdAsync(createdCategory!.Id);
            Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }


        [Test]
        public async Task Delete_ShouldReturnNotFound_WhenNoCategoryWithTheGivenNameExists()
        {

            var nonexistantCategoryId = 99;
            var deleteResponse = await DeleteAsync(nonexistantCategoryId);

            Assert.That(deleteResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.NotFound));

            await AssertThatProblemDetailsContains(nonexistantCategoryId.ToString(), deleteResponse);
        }


        [Test]
        public async Task Delete_ShouldReturnConflict_WhenCategoryHasBooks()
        {
            var createCategory = await CreateAsync(new CreateCategoryDto { Name = CategoryNameHistory });

            // create author

            var createAuthorDto = new CreateAuthorDto { FirstName = "John", LastName = "Doe", YearOfBirth = 1980 };
            var createdAuthorResponse = await _client.PostAsJsonAsync("/api/authors", createAuthorDto);
            var createdAuthor = await createdAuthorResponse.Content.ReadFromJsonAsync<ReadAuthorDetailDto>();

            // create book
            var createBookDto = new CreateBookDto { AuthorIds = [createdAuthor!.Id], Title = "Test", CategoryId = createCategory.Id, TotalCopies = 3 };
            var createBookResponse = await _client.PostAsJsonAsync("/api/books", createBookDto);
            var createdBook = await createBookResponse.Content.ReadFromJsonAsync<ReadBookDto>();

            //delete category
            var deleteResponse = await DeleteAsync(createCategory.Id);
            Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
            await AssertThatProblemDetailsContains(createCategory.Id.ToString(), deleteResponse);
        }


        private static string? GetLocationFrom(HttpResponseMessage response)
        {
            return response.Headers.Location?.ToString();
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            _client.Dispose();
            _factory.Dispose();
        }


        private static async Task<T> ReadResponsePayloadAsync<T>(HttpResponseMessage createResponse)
        {
            return (await createResponse.Content.ReadFromJsonAsync<T>())!;
        }

        private async Task<HttpResponseMessage> PostAsync<T>(T createDto)
        {
            return await _client.PostAsJsonAsync(BaseUrl, createDto);
        }

        private async Task<HttpResponseMessage> GetByIdAsync(int id)
        {
            return await _client.GetAsync($"{BaseUrl}/{id}");
        }

        private async Task<HttpResponseMessage> GetAllAsync()
        {
            return await _client.GetAsync($"{BaseUrl}");
        }

        private async Task<HttpResponseMessage> PutAsync<T>(T updateDto, int id)
        {
            return await _client.PutAsJsonAsync($"{BaseUrl}/{id}", updateDto);
        }
        private async Task<ReadCategoryDto> CreateAsync(CreateCategoryDto createDto)
        {
            var createResponse = await PostAsync(createDto);

            await createResponse.EnsureSuccessStatusCodeWithDetailsAsync();

            return (await ReadResponsePayloadAsync<ReadCategoryDto>(createResponse))!;
        }

        private async Task<HttpResponseMessage> DeleteAsync(int id)
        {
            return await _client.DeleteAsync($"{BaseUrl}/{id}");
        }
        
        private static async Task AssertThatProblemDetailsContains(string message, HttpResponseMessage response)
        {
            var problemDetails = await ReadResponsePayloadAsync<ProblemDetails>(response);

            Assert.That(problemDetails!.Detail, Is.Not.Null);
            Assert.That(problemDetails!.Detail, Does.Contain(message));
        }
    }
}
