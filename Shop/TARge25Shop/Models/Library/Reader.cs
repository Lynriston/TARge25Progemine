namespace TARge25Shop.Models.Library
{
    public class Reader
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public List<Loan> Loans { get; set; } = new List<Loan>();
    }
}
