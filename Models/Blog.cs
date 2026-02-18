namespace MyWebApplication.Models;

public class Blog
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Body { get; set; }
}