namespace TARge25Shop.Models.Library
{
    public class AddBookViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int PublishingYear { get; set; }
        public bool IsAvaliable { get; set; }
        public List<Loan> Loans { get; set; } = new List<Loan>();
    }
}
