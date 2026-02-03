//using BlogWebApp.IService;
//using BlogWebApp.ViewModels;
//using Domain.Bislerium; // Your Comment model namespace
//using Microsoft.AspNetCore.Mvc;
//using System.Security.Claims;

//namespace BlogWebApp.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class CommentController : ControllerBase
//    {
//        private readonly ICommentService _commentService;

//        public CommentController(ICommentService commentService)
//        {
//            _commentService = commentService;
//        }

//        // POST: api/Comment
//        [HttpPost]
//        public async Task<IActionResult> AddComment([FromBody] CommentVm model)
//        {
//            var comment = new Comment
//            {
//                Content = model.Content,
//                BlogId = model.BlogId,
//                UserId = model.UserId
//            };

//            var result = await _commentService.AddCommentAsync(comment);

//            return Ok(result); // You can optionally map to an output VM
//        }

//        // GET: api/Comment/blog/{blogId}
//        [HttpGet("blog/{blogId}")]
//        public async Task<IActionResult> GetCommentsByBlogId(Guid blogId)
//        {
//            var comments = await _commentService.GetCommentsByBlogIdAsync(blogId);
//            return Ok(comments);
//        }

//        // GET: api/Comment/{id}
//        [HttpGet("{id}")]
//        public async Task<IActionResult> GetCommentById(Guid id)
//        {
//            var comment = await _commentService.GetCommentByIdAsync(id);
//            if (comment == null) return NotFound();
//            return Ok(comment);
//        }

//        // PUT: api/Comment/{id}
//        [HttpPut("{id}")]
//        public async Task<IActionResult> UpdateComment(Guid id, [FromBody] CommentVm model)
//        {
//            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

//            var updatedComment = new Comment
//            {
//                Content = model.Content,
//                BlogId = model.BlogId,
//                UserId = userId
//            };

//            var result = await _commentService.UpdateCommentAsync(id, updatedComment);
//            if (result == null) return NotFound();

//            return Ok(result);
//        }

//        // DELETE: api/Comment/{id}
//        [HttpDelete("{id}")]
//        public async Task<IActionResult> DeleteComment(Guid id)
//        {
//            var deleted = await _commentService.DeleteCommentAsync(id);
//            if (!deleted) return NotFound();

//            return Ok(new { message = "Comment deleted successfully" });
//        }

//        // GET: api/Comment/user/{userId}
//        [HttpGet("user/{userId}")]
//        public async Task<IActionResult> GetCommentsByUserId(string userId)
//        {
//            var comments = await _commentService.GetCommentsByUserIdAsync(userId);
//            return Ok(comments);
//        }

//        // GET: api/Comment
//        [HttpGet]
//        public async Task<IActionResult> GetAllComments()
//        {
//            var comments = await _commentService.GetAllCommentsAsync();
//            return Ok(comments);
//        }

//    }
//}

using BlogWebApp.IService;
using BlogWebApp.ViewModels;
using Domain.Bislerium;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BlogWebApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpPost]
        public async Task<IActionResult> AddComment([FromBody] CommentVm model)
        {
            var comment = new Comment
            {
                Content = model.Content,
                BlogId = model.BlogId,
                UserId = model.UserId
            };

            var result = await _commentService.AddCommentAsync(comment);
            return Ok(result);
        }

        [HttpGet("blog/{blogId}")]
        public async Task<IActionResult> GetCommentsByBlogId(Guid blogId)
        {
            var comments = await _commentService.GetCommentsByBlogIdAsync(blogId);
            return Ok(comments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCommentById(Guid id)
        {
            var comment = await _commentService.GetCommentByIdAsync(id);
            if (comment == null) return NotFound();
            return Ok(comment);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateComment(Guid id, [FromBody] CommentVm model)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var updatedComment = new Comment
            {
                Content = model.Content,
                BlogId = model.BlogId,
                UserId = userId
            };

            var result = await _commentService.UpdateCommentAsync(id, updatedComment);
            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(Guid id)
        {
            var deleted = await _commentService.DeleteCommentAsync(id);
            if (!deleted) return NotFound();

            return Ok(new { message = "Comment deleted successfully" });
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetCommentsByUserId(string userId)
        {
            var comments = await _commentService.GetCommentsByUserIdAsync(userId);
            return Ok(comments);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllComments()
        {
            var comments = await _commentService.GetAllCommentsAsync();
            return Ok(comments);
        }
    }
}
