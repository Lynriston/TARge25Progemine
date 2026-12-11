using TARge25Shop.Core.Domain;

namespace TARge25Shop.Models.Library
{
    public class BookDetailViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int PublishingYear { get; set; }
        public bool IsAvaliable { get; set; } = true;
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
