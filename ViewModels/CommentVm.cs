namespace BlogWebApp.ViewModels
{
    public class CommentVm
    {
        public string Content { get; set; }
        public Guid BlogId { get; set; }
        public string UserId { get; set; }
    }
}
