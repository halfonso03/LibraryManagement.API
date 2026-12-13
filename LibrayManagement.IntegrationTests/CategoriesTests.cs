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
        private TestDataFactory _testDataFactory;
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
            _testDataFactory = new TestDataFactory(_client);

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
            await getResponse.AssertThatProblemDetailsContains(999.ToString());

        }


        [Test]
        public async Task GetAll_ShouldReturnAllCreatedCategories()
        {
            await CreateAsync(new CreateCategoryDto { Name = CategoryNameHistory});
            await CreateAsync(new CreateCategoryDto { Name = CategoryNameBiography });

            var response = await GetAllAsync();

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var categories = await response.ReadPayloadAsync<List<ReadCategoryDto>>();
            Assert.That(categories, Is.Not.Null);
            Assert.That(categories.Select(x => x.Name), Is.EqualTo([CategoryNameBiography, CategoryNameHistory]));
        }


        [Test]
        public async Task GetAll_ShouldReturnEmptyCollection_WhenNoCategories()
        {

            var response = await GetAllAsync();

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var categories = await response.ReadPayloadAsync<List<ReadCategoryDto>>();

            Assert.That(categories, Is.Not.Null);
            Assert.That(categories.Select(x => x.Name).Count, Is.EqualTo(0));
        }

        [Test]
        public async Task Create_ShouldReturnCreated_WithCorrectData()
        {
            var createDto = new CreateCategoryDto { Name = CategoryNameHistory };
            var createResponse = await PostAsync<CreateCategoryDto>(createDto);

            Assert.That(createResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.Created));

            ReadCategoryDto? createdCategory = await createResponse.ReadPayloadAsync<ReadCategoryDto>();

            Assert.That(createdCategory, Is.Not.Null);
            Assert.That(createdCategory.Name, Is.EqualTo(CategoryNameHistory));
            Assert.That(createdCategory.Id, Is.GreaterThan(0));
            Assert.That(createResponse.GetLocation(), Does.Contain($"{BaseUrl}/{createdCategory.Id}"));
        }

        [Test]
        public async Task Create_ShouldReturnConflict_WhenNameIsAlreadyTaken()
        {
            await CreateAsync(new CreateCategoryDto { Name = CategoryNameHistory });

            var createDto = new CreateCategoryDto { Name = CategoryNameHistory };
            var createResponse = await PostAsync(createDto);

            Assert.That(createResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.Conflict));

            await createResponse.AssertThatProblemDetailsContains(CategoryNameHistory);
        }

        [Test]
        public async Task Create_ShouldReturnBadRequest_WhenNameIsEmpty()
        {
            var createDto = new CreateCategoryDto { Name = "" };
            var createResponse = await PostAsync(createDto);

            Assert.That(createResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
        }


        [Test]
        public async Task Create_ShouldReturnBadRequest_WhenNameIsTooLong()
        {
            var createDto = new CreateCategoryDto { Name = "VeryLongName_______________________________________________________________________________________________________________" };
            var createResponse = await PostAsync(createDto);

            Assert.That(createResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
        }


        [Test]
        public async Task Update_ShouldReturnUpdatedCategory()
        {
            var createdCategory = await CreateAsync(
                new CreateCategoryDto { Name = CategoryNameHistory });

            var updateDto = new UpdateCategoryDto { Name = CategoryNameBiography };
            var updateResponse = await PutAsync(updateDto, createdCategory!.Id);

            Assert.That(updateResponse.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));

            var updatedCategory = await updateResponse.ReadPayloadAsync<ReadCategoryDto>();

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

            await updateResponse.AssertThatProblemDetailsContains(nonexistantCategoryId.ToString());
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

            await updateResponse.AssertThatProblemDetailsContains(CategoryNameBiography);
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

            await deleteResponse.AssertThatProblemDetailsContains(nonexistantCategoryId.ToString());
        }


        [Test]
        public async Task Delete_ShouldReturnConflict_WhenCategoryHasBooks()
        {
            var createCategory = await CreateAsync(new CreateCategoryDto { Name = CategoryNameHistory });
            var createdAuthor = await _testDataFactory.CreateAuthorAsync();
            var createdBook = await _testDataFactory.CreateBookAsync(
                [createdAuthor!.Id],
                createCategory.Id);

            var deleteResponse = await DeleteAsync(createCategory.Id);
            Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
            await deleteResponse.AssertThatProblemDetailsContains(createCategory.Id.ToString());
        }


        [OneTimeTearDown]
        public void TearDown()
        {
            _client.Dispose();
            _factory.Dispose();
        }


        //private static async Task<T> ReadPayloadAsync<T>(HttpResponseMessage createResponse)
        //{
        //    return (await createResponse.Content.ReadFromJsonAsync<T>())!;
        //}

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

            return (await createResponse.ReadPayloadAsync<ReadCategoryDto>())!;
        }

        private async Task<HttpResponseMessage> DeleteAsync(int id)
        {
            return await _client.DeleteAsync($"{BaseUrl}/{id}");
        }
        
     
    }
}
