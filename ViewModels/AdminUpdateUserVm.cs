namespace BlogWebApp.ViewModels
{
    public class AdminUpdateUserVm
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? Bio { get; set; }
        public string? Address { get; set; }
        public string? Role { get; set; }
        public bool IsDeleted { get; set; }
    }
}
