namespace ShelfTrack.Models
{
    /// DashboardViewModel - podaci za kontrolnu tablu
    public class DashboardViewModel
    {
        public int Total { get; set; }
        public int Available { get; set; }
        public int Lent { get; set; }
        public int Overdue { get; set; }
        public string TopBorrower { get; set; }
        public int TopBorrowerLoans { get; set; }
        public List<Loan> ActiveLoans { get; set; } = new List<Loan>();
    }
}