using Microsoft.AspNetCore.Mvc;
using MyWebApplication.Models;
using System.Linq;


namespace MyWebApplication.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlogsController : ControllerBase
{
    // In-memory storage (same as your List<Blog> in Program.cs)
    private static List<Blog> blogs = new List<Blog>
    {
        new Blog { Id = 1, Title = "First Post", Body = "This is the body of the first post." },
        new Blog { Id = 2, Title = "Second Post", Body = "This is the body of the second post." }
    };

    // GET: api/blogs
    [HttpGet]
    public ActionResult<IEnumerable<Blog>> GetAll()
    {
        return Ok(blogs);
    }

    // GET: api/blogs/5
    [HttpGet("{id:int}")]
    public ActionResult<Blog> GetById(int id)
    {
        var blog = blogs.FirstOrDefault(b => b.Id == id);
        if (blog == null)
            return NotFound();

        return Ok(blog);
    }

    // POST: api/blogs
    [HttpPost]
    public ActionResult<Blog> Create(Blog blog)
    {
        // Validate Id
        if (blog.Id <= 0)
            return BadRequest("Please provide a valid Id greater than zero.");

        // Check duplicate Id
        if (blogs.Any(b => b.Id == blog.Id))
            return BadRequest($"A blog with Id {blog.Id} already exists.");

        blogs.Add(blog);

        return CreatedAtAction(nameof(GetById), new { id = blog.Id }, blog);
    }

    // DELETE: api/blogs/5
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var blog = blogs.FirstOrDefault(b => b.Id == id);
        if (blog == null)
            return NotFound();

        blogs.Remove(blog);
        return NoContent();
    }

    // PUT: api/blogs/5
    [HttpPut("{id:int}")]
    public ActionResult<Blog> Update(int id, Blog updated)
    {
        var index = blogs.FindIndex(b => b.Id == id);
        if (index == -1)
            return NotFound();

        updated.Id = id; // Keep Id unchanged
        blogs[index] = updated;

        return Ok(updated);
    }
}
