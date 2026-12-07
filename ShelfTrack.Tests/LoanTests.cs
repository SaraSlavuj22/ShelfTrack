using ShelfTrack.Models;

namespace ShelfTrack.Tests
{
    public class LoanTests
    {
        [Fact]
        public void IsActive_NotReturned_ReturnsTrue()
        {
            Loan loan = new Loan();

            bool result = loan.IsActive();

            Assert.True(result);
        }

        [Fact]
        public void IsActive_Returned_ReturnsFalse()
        {
            Loan loan = new Loan();
            loan.ReturnedOn = DateTime.Today;

            bool result = loan.IsActive();

            Assert.False(result);
        }

        [Fact]
        public void IsOverdue_DueDateInPast_ReturnsTrue()
        {
            Loan loan = new Loan();
            loan.DueDate = DateTime.Today.AddDays(-3);

            bool result = loan.IsOverdue();

            Assert.True(result);
        }

        [Fact]
        public void IsOverdue_DueDateInFuture_ReturnsFalse()
        {
            Loan loan = new Loan();
            loan.DueDate = DateTime.Today.AddDays(7);

            bool result = loan.IsOverdue();

            Assert.False(result);
        }

        [Fact]
        public void IsOverdue_DueDateToday_ReturnsFalse()
        {
            Loan loan = new Loan();
            loan.DueDate = DateTime.Today;

            bool result = loan.IsOverdue();

            Assert.False(result);
        }

        [Fact]
        public void IsOverdue_NoDueDate_ReturnsFalse()
        {
            Loan loan = new Loan();

            bool result = loan.IsOverdue();

            Assert.False(result);
        }

        [Fact]
        public void IsOverdue_ReturnedLate_ReturnsFalse()
        {
            Loan loan = new Loan();
            loan.DueDate = DateTime.Today.AddDays(-3);
            loan.ReturnedOn = DateTime.Today;

            bool result = loan.IsOverdue();

            Assert.False(result);
        }
    }
}
