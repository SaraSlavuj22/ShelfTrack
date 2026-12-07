using ShelfTrack.Models;

namespace ShelfTrack.Tests
{
    public class BorrowerTests
    {
        [Fact]
        public void FullName_FirstAndLastName_ReturnsBoth()
        {
            Borrower borrower = new Borrower();
            borrower.FirstName = "Marko";
            borrower.LastName = "Marković";

            string result = borrower.FullName();

            Assert.Equal("Marko Marković", result);
        }

        [Fact]
        public void FullName_NoLastName_ReturnsFirstName()
        {
            Borrower borrower = new Borrower();
            borrower.FirstName = "Ana";

            string result = borrower.FullName();

            Assert.Equal("Ana", result);
        }

        [Fact]
        public void NewBorrower_HasNoLoans()
        {
            Borrower borrower = new Borrower();

            Assert.Empty(borrower.Loans);
        }
    }
}
