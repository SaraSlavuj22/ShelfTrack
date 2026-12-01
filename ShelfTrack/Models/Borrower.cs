using System.ComponentModel.DataAnnotations;

namespace ShelfTrack.Models
{
    public class Borrower
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        [Required]
        public string FirstName { get; set; } = "";

        [Required]
        public string LastName { get; set; } = "";

        public string Phone { get; set; }
        public string Email { get; set; }
        public string Note { get; set; }
        public List<Loan> Loans { get; set; } = new List<Loan>();

        /// FullName - ime i prezime pozajmljivaca u jednom stringu
        public string FullName()
        {
            if (LastName == "")
            {
                return FirstName;
            }
            return FirstName + " " + LastName;
        }
    }
}
