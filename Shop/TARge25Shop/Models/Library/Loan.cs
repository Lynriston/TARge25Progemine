namespace TARge25Shop.Models.Library
{
    public class Loan
    {
        public Guid Id { get; set; }
        public string BookId { get; set; }
        public string ReaderId { get; set; }
        public int LoanDate { get; set; }
        public int? ReturnDate { get; set; }
        
    }
}
