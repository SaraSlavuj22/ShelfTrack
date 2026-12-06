using ShelfTrack.Models;
using ShelfTrack.Services;

namespace ShelfTrack.Tests
{
    public class UnitTests
    {
        [Fact]
        public void CleanIsbn_ValidIsbn_ReturnsDigits()
        {
            string result = Helpers.CleanIsbn("978-86-521-0000-1");

            Assert.Equal("9788652100001", result);
        }

        [Fact]
        public void CleanIsbn_TooShort_ReturnsNull()
        {
            string result = Helpers.CleanIsbn("12345");

            Assert.Null(result);
        }

        [Fact]
        public void Status_Lent_ReturnsPozajmljena()
        {
            string result = Helpers.Status(CopyStatus.Lent);

            Assert.Equal("Pozajmljena", result);
        }

        [Fact]
        public void FullName_ReturnsFirstAndLastName()
        {
            Borrower borrower = new Borrower { FirstName = "Marko", LastName = "Marković" };

            Assert.Equal("Marko Marković", borrower.FullName());
        }

        [Fact]
        public void Loan_PastDueDate_IsOverdue()
        {
            Loan loan = new Loan { DueDate = DateTime.Today.AddDays(-3) };

            Assert.True(loan.IsOverdue());
        }

        [Fact]
        public void Loan_Returned_IsNotOverdue()
        {
            Loan loan = new Loan { DueDate = DateTime.Today.AddDays(-3), ReturnedOn = DateTime.Today };

            Assert.False(loan.IsOverdue());
        }
    }
}
