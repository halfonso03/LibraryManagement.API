using LibraryManagement.API.DTOs.Categories;
using LibraryManagement.API.Validators.Categories;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.UnitTests.Validators.Categories
{
    [TestFixture]
    public class CreateCategoryDtoValidatorTests
    {
        private readonly CreateCategoryDtoValidator _cut = new();

        [Test]
        public async Task ShouldReturnFalse_IfNameIsEmpty()
        {
            var dto = new CreateCategoryDto { Name = string.Empty };

            var result = _cut.Validate(dto);

            Assert.That(result.IsValid, Is.False);
        }

        [Test]
        public async Task ShouldReturnFalse_IfNameIsTooLong()
        {
            var dto = new CreateCategoryDto { Name = string.Empty };


            var result = await  _cut.ValidateAsync(dto);

            Assert.That(result.IsValid, Is.False);
        }

        [Test]
        public async Task ShouldReturnTrue_IfNameIsValid()
        {
            var dto = new CreateCategoryDto { Name ="History" };

            var result = await _cut.ValidateAsync(dto);

            Assert.That(result.IsValid, Is.True);
        }


    }
}
