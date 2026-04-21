using Dapper;

namespace Test._Connected;
using Npgsql;
class Program
{
    static void Main(string[] args)
    {
        string connectionString = "Host=localhost;Port=5437;Database=bbq_db;Username=postgres;Password=1234";
        using (var conn = new NpgsqlConnection(connectionString))
        {
            conn.Open();
            using (var cmd = new NpgsqlCommand())
            {
                cmd.Connection = conn;
                    //таблица авторов
                cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS public.authors (
                id SERIAL PRIMARY KEY,
                name TEXT NOT NULL,
                bio TEXT
            );";
                cmd.ExecuteNonQuery();
                //таблица постов со связью к авторам
                cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS public.posts (
                    id SERIAL PRIMARY KEY,
                    title TEXT NOT NULL,
                    content TEXT,
                    author_id INTEGER REFERENCES public.authors(id) ON DELETE CASCADE
                );";
                cmd.ExecuteNonQuery();
            }
            Console.WriteLine("Таблицы авторов и постов проверены/созданы успешно.");
        }
// Создаем экземпляр репозитория
        var repository = new AuthorRepository(connectionString);

// Подготавливаем данные для вставки (список авторов)
        var authors = new List<Author>
        {
            new Author { Name = "Александр Пушкин", Bio = "Великий русский поэт" },
            new Author { Name = "Николай Гоголь", Bio = "Классик русской литературы" },
            new Author { Name = "Антон Чехов", Bio = "Мастер короткого рассказа" }
        };

// Вызываем  метод и сохраняем результат (количество строк) в переменную
        Console.WriteLine("Начинаю массовую вставку...");
        int count = repository.BulkInsertAuthors(authors);

// Выводим результат в консоль
        Console.WriteLine($"Успешно добавлено авторов: {count}");
        
        var posts = new List<Post>
        {
            new Post { Title = "Евгений Онегин", Content = "Роман в стихах", Author_Id = 1 },
            new Post { Title = "Мертвые души", Content = "Поэма о Чичикове", Author_Id = 2 },
            new Post { Title = "Хамелеон", Content = "Рассказ о полицейском надзирателе Очумелове", Author_Id = 3 }
        };
        // Вставляем список постов
        Console.WriteLine("Начинаю вставку постов...");
        using (var conn = new NpgsqlConnection(connectionString))
        {
            const string sqlInsertPost = "INSERT INTO public.posts (title, content, author_id) VALUES (@Title, @Content, @Author_Id)";
            conn.Execute(sqlInsertPost, posts);
        }

        //посты вместе с авторами
        Console.WriteLine("\nПолучение постов с авторами из БД...");
        var postsWithAuthors = repository.GetPostsWithAuthors();

        foreach (var post in postsWithAuthors)
        {
            // Выводим данные поста и вложенного объекта Author
            Console.WriteLine($"Пост: {post.Title} | Автор: {post.Author.Name} ({post.Author.Bio})");
        }
        int[] targetIds = { 1, 3 };

        Console.WriteLine($"\n--- Фильтрация постов по ID авторов: {string.Join(", ", targetIds)} ---");

// 

        var filteredResults = repository.GetPostsByAuthorIds(targetIds);

// результат
        foreach (var post in filteredResults)
        {
            Console.WriteLine($"Найдено: [{post.Title}] | Автор: {post.Author.Name} (ID: {post.Author_Id})");
        }

// Тест на устойчивость к пустому массиву 
        Console.WriteLine("\n--- Тест с пустым списком ID ---");
        var emptyResults = repository.GetPostsByAuthorIds(new int[] { });
        Console.WriteLine($"Количество найденных постов: {emptyResults.Count()}");
    }
}