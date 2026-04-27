

namespace Test._Connected;
using Npgsql;
using Dapper;

public class Operations
{
    private readonly string _connectionString;

    public Operations(string connectionString)
    {
        _connectionString = connectionString;
    }

// Метод для создания всех таблиц и очистки данных
    public void PrepareDatabase()
    {
        using (var conn = new NpgsqlConnection(_connectionString))
        {
            const string sql = @"
                CREATE TABLE IF NOT EXISTS public.authors (
                    id SERIAL PRIMARY KEY,
                    name TEXT NOT NULL,
                    bio TEXT
                );

                CREATE TABLE IF NOT EXISTS public.posts (
                    id SERIAL PRIMARY KEY,
                    title TEXT NOT NULL,
                    content TEXT,
                    author_id INTEGER REFERENCES public.authors(id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS public.post_authors (
                    post_id INTEGER REFERENCES public.posts(id) ON DELETE CASCADE,
                    author_id INTEGER REFERENCES public.authors(id) ON DELETE CASCADE,
                    PRIMARY KEY (post_id, author_id)
                );

                -- Очистка и сброс ID
                TRUNCATE public.authors, public.posts, public.post_authors RESTART IDENTITY CASCADE;";

            conn.Execute(sql);
        }
    }

    // операция READ
    public IEnumerable<Author> GetAllAuthors()
    {
        const string sql = "SELECT * FROM public.authors";
        using (var conn = new NpgsqlConnection(_connectionString))
        {
            return conn.Query<Author>(sql);
        }
    }

    //операция UPDATE
    public void UpdateAuthorBio(int id, string newBio)
    {
        const string sql = "UPDATE public.authors SET bio = @Bio WHERE id = @Id";
        using (var conn = new NpgsqlConnection(_connectionString))
        {
            conn.Execute(sql, new { Bio = newBio, Id = id });
        }
    }

    //операция DELETE
    public void DeletePost(int id)
    {
        const string sql = "DELETE FROM public.posts WHERE id = @Id";
        using (var conn = new NpgsqlConnection(_connectionString))
        {
            conn.Execute(sql, new { Id = id });
        }
    }
}
