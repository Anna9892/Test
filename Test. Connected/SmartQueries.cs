using Dapper;
using Npgsql;
namespace Test._Connected;

public class SmartQueries
{
    private readonly string _connectionString;

    public SmartQueries(string connectionString)
    {
        _connectionString = connectionString;
    }

    // 1. ИТОГИ. Подсчет общего количества записей
    public (int authorsCount, int postsCount) GetGeneralStats()
    {
        const string sql = @"
            SELECT 
                (SELECT COUNT(*) FROM public.authors) AS authors_count,
                (SELECT COUNT(*) FROM public.posts) AS posts_count";

        using (var conn = new NpgsqlConnection(_connectionString))
        {
            var result = conn.QuerySingle(sql);
            return ((int)result.authors_count, (int)result.posts_count);
        }
    }

    // 2. РЕЙТИНГ.Топ авторов по количеству написанных ими постов
    public IEnumerable<dynamic> GetTopProductiveAuthors(int limit = 3)
    {
        // Считаем и основные посты (author_id), и участие в соавторстве (post_authors)
        const string sql = @"
            SELECT a.name AS Name, COUNT(all_p.id) AS TotalPosts
            FROM public.authors a
            LEFT JOIN (
                SELECT id, author_id FROM public.posts
                UNION ALL
                SELECT post_id, author_id FROM public.post_authors
            ) all_p ON a.id = all_p.author_id
            GROUP BY a.id, a.name
            ORDER BY TotalPosts DESC
            LIMIT @Limit";

        using (var conn = new NpgsqlConnection(_connectionString))
        {
            return conn.Query(sql, new { Limit = limit });
        }
    }

    // 3. ГРУППИРОВКА.Классификация авторов по командной работе
    public IEnumerable<dynamic> GetAuthorCollaborationStats()
    {
        const string sql = @"
        SELECT 
            CASE 
                WHEN pa.post_id IS NOT NULL THEN 'Командный игрок (есть соавторы)'
                ELSE 'Одиночка (пишет сам)'
            END AS WorkStyle,
            COUNT(DISTINCT p.id) AS PostsCount
        FROM public.posts p
        LEFT JOIN public.post_authors pa ON p.id = pa.post_id
        GROUP BY WorkStyle
        ORDER BY PostsCount DESC";

        using (var conn = new NpgsqlConnection(_connectionString))
        {
            return conn.Query(sql);
        }
    }
}