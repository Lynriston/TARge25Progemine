namespace TARge25Shop.Models.Library
{
    public class BookViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int PublishingYear { get; set; }
        public bool IsAvaliable { get; set; }
        public List<Loan> Loans { get; set; } = new List<Loan>();

    }
}
