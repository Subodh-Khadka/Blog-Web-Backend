using BlogWebApp.IService;
using BlogWebApp.ViewModels;
using Domain.Bislerium;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BlogWebApp.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class BlogController : ControllerBase
    {
        private readonly IBlogService _blogService;

        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        [Authorize]
        // POST: api/Blog
        [HttpPost]
        public async Task<IActionResult> AddBlog([FromForm] BlogVm model, IFormFile image)
        {
            if (model == null)
                return BadRequest("Blog data is required");

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized("User not logged in");

            var blog = new Blog
            {
                Title = model.Title,
                Description = model.Description,
                CreatedDateTime = DateTime.Now,
                UpdatedDateTime = DateTime.Now,
                UserId = userId   
            };

            var result = await _blogService.AddBlogAsync(blog, image);
            return Ok(MapToOutputVm(result));
        }


        // GET: api/Blog
        [HttpGet]
        public async Task<IActionResult> GetAllBlogs(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 5)
        {
            var result = await _blogService.GetAllBlogsAsync(pageNumber, pageSize);
            return Ok(new
            {
                result.PageNumber,
                result.PageSize,
                result.TotalItems,
                result.TotalPages,
                Items = result.Items.Select(MapToOutputVm)
            });
        }

        // GET: api/Blog/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBlogById(Guid id)
        {
            var blog = await _blogService.GetBlogByIdAsync(id);
            if (blog == null) return NotFound();

            return Ok(MapToOutputVm(blog));
        }

        [Authorize]
        // PUT: api/Blog/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBlog(Guid id, [FromForm] BlogVm model, IFormFile? image)
        {
            if (model == null)
                return BadRequest("Blog data is required");

            var blogToUpdate = new Blog
            {
                Title = model.Title,
                Description = model.Description
            };

            var updatedBlog = await _blogService.UpdateBlogAsync(id, blogToUpdate, image);
            return Ok(MapToOutputVm(updatedBlog));
        }

        [Authorize]
        // DELETE: api/Blog/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBlog(Guid id)
        {
            var success = await _blogService.DeleteBlogAsync(id);
            if (!success) return NotFound();

            return Ok(new { message = "Blog deleted successfully" });
        }

        [Authorize]
        // GET: api/Blog/user/{userId}
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetBlogsByUserId(string userId)
        {
            var blogs = await _blogService.GetBlogsByUserIdAsync(userId);
            return Ok(blogs.Select(MapToOutputVm));
        }

        // Private helper method
        private BlogOutputVm MapToOutputVm(Blog blog)
        {
            return new BlogOutputVm
            {
                Id = blog.Id,
                Title = blog.Title,
                Description = blog.Description,
                UserId = blog.UserId,
                Image = blog.Image,
                CreatedDateTime = blog.CreatedDateTime
            };
        }
    }
}
