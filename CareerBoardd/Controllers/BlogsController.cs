using Application.Blogs.Commands;
using Application.Blogs.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CareerBoardd.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlogsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetPublished(CancellationToken cancellationToken)
    {
        var posts = await mediator.Send(new GetPublishedBlogPostsQuery(), cancellationToken);
        return Ok(posts);
    }

    [HttpGet("{blogPostId:int}")]
    public async Task<IActionResult> GetById(int blogPostId, CancellationToken cancellationToken)
    {
        var post = await mediator.Send(new GetBlogPostByIdQuery(blogPostId), cancellationToken);
        return post is null ? NotFound() : Ok(post);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBlogPostCommand command, CancellationToken cancellationToken)
    {
        var id = await mediator.Send(command, cancellationToken);
        return Ok(new { id });
    }

    [HttpPut("{blogPostId:int}")]
    public async Task<IActionResult> Update(int blogPostId, UpdateBlogPostCommand command, CancellationToken cancellationToken)
    {
        if (blogPostId != command.BlogPostId)
        {
            return BadRequest("Route id and body id do not match.");
        }

        var result = await mediator.Send(command, cancellationToken);
        return result ? NoContent() : NotFound();
    }

    [HttpDelete("{blogPostId:int}")]
    public async Task<IActionResult> Delete(int blogPostId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteBlogPostCommand(blogPostId), cancellationToken);
        return result ? NoContent() : NotFound();
    }

    [HttpPost("{blogPostId:int}/publish")]
    public async Task<IActionResult> Publish(int blogPostId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PublishBlogPostCommand(blogPostId), cancellationToken);
        return result ? Ok() : NotFound();
    }
}
