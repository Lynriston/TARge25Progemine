using TARge25Shop.Core.Domain;

namespace TARge25Shop.Models.Library
{
    public class AddReaderViewModel
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
