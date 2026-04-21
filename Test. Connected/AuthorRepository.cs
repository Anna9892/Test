using Dapper;
using Npgsql;

namespace Test._Connected;

public class AuthorRepository
{
    private readonly string _connectionString;

    public AuthorRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public int BulkInsertAuthors(IEnumerable<Author> authors)
    {
        
        const string sql = "INSERT INTO public.authors (name, bio) VALUES (@Name, @Bio)";

        using (var connection = new NpgsqlConnection(_connectionString))
        {
            // Dapper сам сопоставит @Name со свойством Author.Name 
            // и @Bio со свойством Author.Bio
            return connection.Execute(sql, authors);
        }
    }
    public IEnumerable<Post> GetPostsWithAuthors()
    {
        const string sql = @"
            SELECT p.*, a.* 
            FROM public.posts p 
            JOIN public.authors a ON p.author_id = a.id";

        using (var connection = new NpgsqlConnection(_connectionString))
        {
            return connection.Query<Post, Author, Post>(sql,(post, author) =>
                {
                    post.Author = author;
                    return post;
                },
                splitOn: "id"
            );
        }
    }
    //Фильтрация по массиву ID
    public IEnumerable<Post> GetPostsByAuthorIds(int[] authorIds)
    {
        // Проверка на пустой массив 
        if (authorIds == null || authorIds.Length == 0)
        {
            return Enumerable.Empty<Post>();
        }

        const string sql = @"
    SELECT 
        p.id, p.title, p.content, p.author_id, 
        a.id AS Id, a.name AS Name, a.bio AS Bio 
    FROM public.posts p 
    JOIN public.authors a ON p.author_id = a.id
    WHERE p.author_id = ANY(@Ids)"; 

        using (var connection = new NpgsqlConnection(_connectionString))
        {
            return connection.Query<Post, Author, Post>(
                sql,
                (post, author) =>
                {
                    post.Author = author;
                    return post;
                },
                new { Ids = authorIds },
                splitOn: "Id" 
            );
        }
    }
}

