namespace TARge25Shop.Models.Library
{
    public class AddUpdateBookViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int PublishingYear { get; set; }
        public bool IsAvaliable { get; set; }
    }
}
