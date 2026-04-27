using Dapper;

namespace Test._Connected;
using Npgsql;
class Program
{
    static void Main(string[] args)
    {
        string connectionString = "Host=localhost;Port=5437;Database=bbq_db;Username=postgres;Password=1234";
        
        // Инициализация базы через класс Operations
        var op = new Operations(connectionString);
        op.PrepareDatabase();
        
        Console.WriteLine("База данных настроена и очищена.");
   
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
        
        Console.WriteLine("\n--- Связывание соавторов ---");


        int firstPostId = 1;
        int[] coAuthorIds = { 2, 3 };

        int linksCreated = repository.AddCoAuthors(firstPostId, coAuthorIds);
        Console.WriteLine($"Добавлено соавторов для поста #{firstPostId}: {linksCreated}");


        repository.AddCoAuthors(2, new[] { 1 });
       
        var authorsFromDb = op.GetAllAuthors();
            Console.WriteLine("\nСписок авторов из базы:");
            foreach (var a in authorsFromDb)
            {
                Console.WriteLine($"- {a.Name} (ID: {a.Id})");
            }
            
            Console.WriteLine("\n--- Обновление биографии Пушкина ---");
            op.UpdateAuthorBio(1, "Новая биография: Великий поэт, драматург и прозаик.");
            Console.WriteLine("Готово! Проверьте результат:");
            //проверить, что update работает
            var pushkin = op.GetAllAuthors().FirstOrDefault(a => a.Id == 1);
            Console.WriteLine($"Обновленное био: {pushkin?.Bio}");
            
            Console.WriteLine("\n--- Удаление поста №3 (Хамелеон) ---");
            op.DeletePost(3);
            
            //SmartQueries 
            var smart = new SmartQueries(connectionString);
            
                // Итоги
            var stats = smart.GetGeneralStats();
            Console.WriteLine($"Статистика базы: Авторов - {stats.authorsCount}, Постов - {stats.postsCount}");
         
            // Рейтинг
            Console.WriteLine("\nТоп-3 продуктивных автора:");
            var topAuthors = smart.GetTopProductiveAuthors(3);
            foreach (var row in topAuthors)
            {
               Console.WriteLine($"- {row.name}: {row.totalposts} постов");
            }
            // Группировка
            Console.WriteLine("\nРаспределение по стилю работы:");
            var collaboration = smart.GetAuthorCollaborationStats();
            foreach (var group in collaboration)
            {
                Console.WriteLine($"* {group.workstyle}: {group.postscount} шт.");
            }
    }
}