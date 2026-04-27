namespace Test._Connected;

public class Post
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    
    // связь 1-ко-многим 
    public int Author_Id { get; set; } 
    public Author Author { get; set; } 

    // связь многие-ко-многим
    public List<Author> Authors { get; set; } = new List<Author>();
}