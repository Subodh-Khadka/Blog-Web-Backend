namespace BlogWebApp.ViewModels
{
    public class CommentOutputVm
    {
        public Guid Id { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public Guid BlogId { get; set; }
        public string BlogTitle { get; set; }
    }
}
