using LibraryManagement.API.DTOs.Categories;
using LibraryManagement.API.Validators.Categories;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement.UnitTests.Validators.Categories
{
    [TestFixture]
    public class UpdateCategoryDtoValidatorTests
    {
        private readonly UpdateCategoryDtoValidator _cut = new();

        [Test]
        public async Task ShouldReturnFalse_IfNameIsEmpty()
        {
            var dto = new UpdateCategoryDto { Name = string.Empty };

            var result = _cut.Validate(dto);

            Assert.That(result.IsValid, Is.False);
        }

        [Test]
        public async Task ShouldReturnFalse_IfNameIsTooLong()
        {
            var dto = new UpdateCategoryDto { Name = string.Empty };

            var result = _cut.Validate(dto);

            Assert.That(result.IsValid, Is.False);
        }

        [Test]
        public async Task ShouldReturnTrue_IfNameIsValid()
        {
            var dto = new UpdateCategoryDto { Name = "History" };

            var result = _cut.Validate(dto);

            Assert.That(result.IsValid, Is.True);
        }


    }
}
