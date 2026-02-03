//namespace BlogWebApp.Service
//{
//    using BlogWebApp.Data;
//    using BlogWebApp.IService;
//    using Domain.Bislerium;
//    using Microsoft.EntityFrameworkCore;
//    using System;


//    public class CommentService : ICommentService
//    {
//        private readonly ApplicationDbContext _context;

//        public CommentService(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        public async Task<Comment> AddCommentAsync(Comment comment)
//        {
//            comment.Id = Guid.NewGuid();
//            comment.CreatedDate = DateTime.UtcNow;

//            await _context.Comments.AddAsync(comment);
//            await _context.SaveChangesAsync();
//            return comment;
//        }

//        public async Task<IEnumerable<Comment>> GetCommentsByBlogIdAsync(Guid blogId)
//        {
//            return await _context.Comments
//                .Where(c => c.BlogId == blogId && !c.IsDeleted)
//                .Include(c => c.User)
//                .OrderByDescending(c => c.CreatedDate)
//                .ToListAsync();
//        }

//        public async Task<Comment> GetCommentByIdAsync(Guid id)
//        {
//            return await _context.Comments
//                .Include(c => c.User)
//                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
//        }

//        public async Task<Comment> UpdateCommentAsync(Guid id, Comment updatedComment)
//        {
//            var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
//            if (comment == null) return null;

//            comment.Content = updatedComment.Content;
//            comment.UpdateDate = DateTime.UtcNow;

//            await _context.SaveChangesAsync();
//            return comment;
//        }


//        // Soft delete a comment
//        public async Task<bool> DeleteCommentAsync(Guid id)
//        {
//            var comment = await _context.Comments.FindAsync(id);
//            if (comment == null || comment.IsDeleted) return false;

//            comment.IsDeleted = true;
//            await _context.SaveChangesAsync();
//            return true;
//        }
//        public async Task<IEnumerable<Comment>> GetCommentsByUserIdAsync(string userId)
//        {
//            return await _context.Comments
//                .Where(c => c.UserId == userId && !c.IsDeleted)
//                .Include(c => c.Blog)
//                .OrderByDescending(c => c.CreatedDate)
//                .ToListAsync();
//        }

//        public async Task<IEnumerable<Comment>> GetAllCommentsAsync()
//        {
//            return await _context.Comments
//                .Where(c => !c.IsDeleted)
//                .Include(c => c.User)
//                .Include(c => c.Blog)
//                .OrderByDescending(c => c.CreatedDate)
//                .ToListAsync();
//        }

//    }

//}


using BlogWebApp.Data;
using BlogWebApp.IService;
using BlogWebApp.ViewModels;
using Domain.Bislerium;
using Microsoft.EntityFrameworkCore;

namespace BlogWebApp.Service
{
    public class CommentService : ICommentService
    {
        private readonly ApplicationDbContext _context;

        public CommentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CommentOutputVm> AddCommentAsync(Comment comment)
        {
            comment.Id = Guid.NewGuid();
            comment.CreatedDate = DateTime.UtcNow;

            await _context.Comments.AddAsync(comment);
            await _context.SaveChangesAsync();

            return MapToOutputVm(comment);
        }

        public async Task<IEnumerable<CommentOutputVm>> GetCommentsByBlogIdAsync(Guid blogId)
        {
            var comments = await _context.Comments
                .Where(c => c.BlogId == blogId && !c.IsDeleted)
                .Include(c => c.User)
                .Include(c => c.Blog)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();

            return comments.Select(c => MapToOutputVm(c));
        }

        public async Task<CommentOutputVm> GetCommentByIdAsync(Guid id)
        {
            var comment = await _context.Comments
                .Include(c => c.User)
                .Include(c => c.Blog)
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (comment == null) return null;

            return MapToOutputVm(comment);
        }

        public async Task<CommentOutputVm> UpdateCommentAsync(Guid id, Comment updatedComment)
        {
            var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            if (comment == null) return null;

            comment.Content = updatedComment.Content;
            comment.UpdateDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToOutputVm(comment);
        }

        public async Task<bool> DeleteCommentAsync(Guid id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null || comment.IsDeleted) return false;

            comment.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CommentOutputVm>> GetCommentsByUserIdAsync(string userId)
        {
            var comments = await _context.Comments
                .Where(c => c.UserId == userId && !c.IsDeleted)
                .Include(c => c.User)
                .Include(c => c.Blog)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();

            return comments.Select(c => MapToOutputVm(c));
        }

        public async Task<IEnumerable<CommentOutputVm>> GetAllCommentsAsync()
        {
            var comments = await _context.Comments
                .Where(c => !c.IsDeleted)
                .Include(c => c.User)
                .Include(c => c.Blog)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();

            return comments.Select(c => MapToOutputVm(c));
        }

        private CommentOutputVm MapToOutputVm(Comment c)
        {
            return new CommentOutputVm
            {
                Id = c.Id,
                Content = c.Content,
                CreatedDate = c.CreatedDate,
                UserId = c.UserId,
                UserName = c.User?.UserName,
                BlogId = c.BlogId,
                BlogTitle = c.Blog?.Title
            };
        }
    }
}
