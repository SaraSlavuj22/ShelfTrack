using ShelfTrack.Models;

namespace ShelfTrack.Tests
{
    public class ModelDefaultsTests
    {
        [Fact]
        public void NewBookCopy_IsAvailable()
        {
            BookCopy copy = new BookCopy();

            Assert.Equal(CopyStatus.Available, copy.Status);
        }

        [Fact]
        public void NewBookCopy_IsInGoodCondition()
        {
            BookCopy copy = new BookCopy();

            Assert.Equal(BookCondition.Good, copy.Condition);
        }

        [Fact]
        public void NewBookCopy_IsNotRead()
        {
            BookCopy copy = new BookCopy();

            Assert.False(copy.IsRead);
        }

        [Fact]
        public void NewUser_HasUserRole()
        {
            User user = new User();

            Assert.Equal("User", user.Role);
        }

        [Fact]
        public void NewLoan_LentToday()
        {
            Loan loan = new Loan();

            Assert.Equal(DateTime.Today, loan.LentOn);
        }
    }
}
