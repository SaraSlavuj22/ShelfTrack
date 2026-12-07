using ShelfTrack.Models;
using ShelfTrack.Services;

namespace ShelfTrack.Tests
{
    public class HelpersTests
    {
        [Fact]
        public void CleanIsbn_WithDashes_ReturnsOnlyDigits()
        {
            string isbn = "978-86-521-0000-1";

            string result = Helpers.CleanIsbn(isbn);

            Assert.Equal("9788652100001", result);
        }

        [Fact]
        public void CleanIsbn_WithSpaces_ReturnsOnlyDigits()
        {
            string isbn = "978 86 521 0000 1";

            string result = Helpers.CleanIsbn(isbn);

            Assert.Equal("9788652100001", result);
        }

        [Fact]
        public void CleanIsbn_TooShort_ReturnsNull()
        {
            string result = Helpers.CleanIsbn("12345");

            Assert.Null(result);
        }

        [Fact]
        public void CleanIsbn_WithLetters_ReturnsNull()
        {
            string result = Helpers.CleanIsbn("978865210000A");

            Assert.Null(result);
        }

        [Fact]
        public void CleanIsbn_Empty_ReturnsNull()
        {
            string result = Helpers.CleanIsbn("");

            Assert.Null(result);
        }

        [Theory]
        [InlineData(CopyStatus.Available, "Dostupna")]
        [InlineData(CopyStatus.Lent, "Pozajmljena")]
        [InlineData(CopyStatus.Lost, "Izgubljena")]
        public void Status_ReturnsSerbianText(CopyStatus status, string expected)
        {
            string result = Helpers.Status(status);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData(BookCondition.New, "Nova")]
        [InlineData(BookCondition.Good, "Dobra")]
        [InlineData(BookCondition.Worn, "Pohabana")]
        [InlineData(BookCondition.Damaged, "Oštećena")]
        public void Condition_ReturnsSerbianText(BookCondition condition, string expected)
        {
            string result = Helpers.Condition(condition);

            Assert.Equal(expected, result);
        }
    }
}
