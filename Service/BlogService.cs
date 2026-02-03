using BlogWebApp.Data;
using BlogWebApp.IService;
using BlogWebApp.ViewModels;
using Domain.Bislerium;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace BlogWebApp.Service
{
    public class BlogService : IBlogService
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public BlogService(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        private async Task<string> SaveImageAsync(IFormFile image)
        {
            if (image == null || image.Length == 0)
                return null;

            // Ensure wwwroot path
            var webRoot = _env.WebRootPath;
            if (string.IsNullOrEmpty(webRoot))
                webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            var folderPath = Path.Combine(webRoot, "Images", "BlogImages");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
            var filePath = Path.Combine(folderPath, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await image.CopyToAsync(stream);

            return $"/Images/BlogImages/{fileName}";
        }


        public async Task<Blog> AddBlogAsync(Blog blog, IFormFile image)
        {
            if (blog == null)
                throw new ArgumentNullException(nameof(blog));

            blog.Id = Guid.NewGuid();
            blog.CreatedDateTime = DateTime.Now;
            blog.UpdatedDateTime = DateTime.Now;

            if (image != null)
                blog.Image = await SaveImageAsync(image);

            var result = await _db.Blogs.AddAsync(blog);
            await _db.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<PaginatedResponse<Blog>> GetAllBlogsAsync(int pageNumber, int pageSize)
        {
            var query = _db.Blogs.Where(b => !b.IsDeleted)
                                 .Include(b => b.User)
                                 .Include(b => b.Comments.Where(c => !c.IsDeleted))
                                 .OrderByDescending(b => b.CreatedDateTime)
                                 .AsQueryable();

            var totalItems = await query.CountAsync();

            var blogs = await query.Skip((pageNumber - 1) * pageSize)
                                    .Take(pageSize)
                                    .ToListAsync();

            return new PaginatedResponse<Blog>
            {
                Items = blogs,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
            };
        }

        public async Task<Blog> GetBlogByIdAsync(Guid id)
        {
            return await _db.Blogs
                .Include(b => b.User)
                .Include(b => b.Comments.Where(c => !c.IsDeleted))
                .FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted);
        }

        public async Task<Blog> UpdateBlogAsync(Guid blogId, Blog blog, IFormFile image)
        {
            var existingBlog = await _db.Blogs.FindAsync(blogId);
            if (existingBlog == null)
                throw new KeyNotFoundException("Blog not found");

            // Update text fields
            existingBlog.Title = blog.Title;
            existingBlog.Description = blog.Description;
            existingBlog.UpdatedDateTime = DateTime.Now;

            // Only update image if a new one is provided
            if (image != null && image.Length > 0)
            {
                existingBlog.Image = await SaveImageAsync(image);
            }
            // Otherwise, keep the previous image (no action needed)

            _db.Blogs.Update(existingBlog);
            await _db.SaveChangesAsync();
            return existingBlog;
        }


        public async Task<bool> DeleteBlogAsync(Guid id)
        {
            var blog = await _db.Blogs.FindAsync(id);
            if (blog == null || blog.IsDeleted) // already deleted
                return false;

            // Soft delete
            blog.IsDeleted = true;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Blog>> GetBlogsByUserIdAsync(string userId)
        {
            return await _db.Blogs
                .Where(b => b.UserId == userId && !b.IsDeleted)
                .Include(b => b.User)
                .Include(b => b.Comments.Where(c => !c.IsDeleted))
                .ToListAsync();
        }

    }
}
