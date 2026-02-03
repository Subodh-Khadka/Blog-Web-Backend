namespace BlogWebApp.ViewModels
{
    public class BlogOutputVm
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string UserId { get; set; }
        public string Image { get; set; }
        public DateTime CreatedDateTime { get; set; }
    }
}
