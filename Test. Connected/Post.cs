namespace Test._Connected;

public class Post
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public int Author_Id { get; set; }
// Для задания №2
    public Author Author { get; set; }
}