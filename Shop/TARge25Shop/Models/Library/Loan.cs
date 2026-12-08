namespace TARge25Shop.Models.Library
{
    public class Loan
    {
        public Guid Id { get; set; }
        public string BookId { get; set; }
        public string ReaderId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        
    }
}
