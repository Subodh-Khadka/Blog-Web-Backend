//using Domain.Bislerium;

//namespace BlogWebApp.IService
//{
//    public interface ICommentService
//    {
//        Task<Comment> AddCommentAsync(Comment comment);
//        Task<IEnumerable<Comment>> GetCommentsByBlogIdAsync(Guid blogId);
//        Task<Comment> GetCommentByIdAsync(Guid id);
//        Task<Comment> UpdateCommentAsync(Guid id, Comment updatedComment);
//        Task<bool> DeleteCommentAsync(Guid id);
//        Task<IEnumerable<Comment>> GetCommentsByUserIdAsync(string userId);
//        Task<IEnumerable<Comment>> GetAllCommentsAsync();

//    }


//}

using Domain.Bislerium;
using BlogWebApp.ViewModels;

namespace BlogWebApp.IService
{
    public interface ICommentService
    {
        Task<CommentOutputVm> AddCommentAsync(Comment comment);
        Task<IEnumerable<CommentOutputVm>> GetCommentsByBlogIdAsync(Guid blogId);
        Task<CommentOutputVm> GetCommentByIdAsync(Guid id);
        Task<CommentOutputVm> UpdateCommentAsync(Guid id, Comment updatedComment);
        Task<bool> DeleteCommentAsync(Guid id);
        Task<IEnumerable<CommentOutputVm>> GetCommentsByUserIdAsync(string userId);
        Task<IEnumerable<CommentOutputVm>> GetAllCommentsAsync();
    }
}
