
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LibraryManager
{
    public class LibraryCollectionManager
    {
        private BookLinkedList _collection;
        private string _filename;

        public LibraryCollectionManager(string[] args)
        {
            _collection = new BookLinkedList();
            _filename = GetFilename(args);
            BookJsonSerializer.LoadFromFile(_collection, _filename);
        }

      

        private string GetFilename(string[] args)
        {
            // Проверка аргументов командной строки
            if (args.Length > 0)
                return args[0];

            // Проверка переменной окружения
            var envFile = Environment.GetEnvironmentVariable("LIBRARY_FILE");
            if (!string.IsNullOrEmpty(envFile))
                return envFile;

            // Ввод пользователя
            Console.Write("Введите имя файла для хранения данных (по умолчанию library.json): ");
            var filename = Console.ReadLine()?.Trim();
            return string.IsNullOrEmpty(filename) ? "library.json" : filename;
        }

        public void Run()
        {
            Console.WriteLine("\n" + new string('═', 60));
            Console.WriteLine("   СИСТЕМА УПРАВЛЕНИЯ БИБЛИОТЕКОЙ");
            Console.WriteLine(new string('═', 60));
            Console.WriteLine("Введите 'help' для просмотра доступных команд");
            Console.WriteLine(new string('═', 60) + "\n");

            while (true)
            {
                try
                {
                    Console.Write("library> ");
                    var input = Console.ReadLine()?.Trim();

                    if (string.IsNullOrEmpty(input))
                        continue;

                    if (!ProcessCommand(input))
                        break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"✗ Ошибка: {ex.Message}");
                }
            }
        }

        private bool ProcessCommand(string commandLine)
        {
            var parts = commandLine.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                return true;

            var command = parts[0].ToLower();
            var args = parts.Skip(1).ToArray();

            switch (command)
            {
                case "help":
                    CmdHelp();
                    break;
                case "info":
                    CmdInfo();
                    break;
                case "show":
                    CmdShow();
                    break;
                case "insert":
                    CmdInsert();
                    break;
                case "update":
                    CmdUpdate(args);
                    break;
                case "remove_key":
                    CmdRemoveKey(args);
                    break;
                case "clear":
                    CmdClear();
                    break;
                case "save":
                    BookJsonSerializer.SaveToFile(_collection, _filename);
                    break;
                case "execute_script":
                    CmdExecuteScript(args);
                    break;
                case "replace_if_lower":
                    CmdReplaceIfLower(args);
                    break;
                case "filter_year":
                    CmdFilterYear(args);
                    break;
                case "filter_author":
                    CmdFilterAuthor(args);
                    break;
                case "filter_genre":
                    CmdFilterGenre(args);
                    break;
                case "group_by_year":
                    CmdGroupByYear();
                    break;
                case "group_by_author":
                    CmdGroupByAuthor();
                    break;
                case "group_by_genre":

                    CmdGroupByGenre();
                    break;
                case "exit":
                    return CmdExit();
                default:
                    Console.WriteLine($"✗ Неизвестная команда: {command}. Введите 'help' для справки.");
                    break;
            }

            return true;
        }

        private void CmdHelp()
        {
            Console.WriteLine(@"
╔══════════════════════════════════════════════════════════════╗
║                    ДОСТУПНЫЕ КОМАНДЫ                         ║
╠══════════════════════════════════════════════════════════════╣
║ help                    - справка по командам                ║
║ info                    - информация о коллекции             ║
║ show                    - показать все элементы              ║
║ insert                  - добавить новую книгу               ║
║ update <id>             - обновить книгу по ID               ║
║ remove_key <id>         - удалить книгу по ID                ║
║ clear                   - очистить коллекцию                 ║
║ save                    - сохранить в файл                   ║
║ execute_script <file>   - выполнить команды из файла         ║
║ replace_if_lower <id>   - заменить если год меньше           ║
║ filter_year <year>      - показать книги по году             ║
║ filter_author <author>  - показать книги по автору           ║
║ filter_genre <genre>    - показать книги по жанру            ║
║ group_by_year           - группировать по году               ║
║ group_by_author         - группировать по автору             ║
║ group_by_genre          - группировать по жанру              ║
║ exit                    - выход из программы                 ║
╚══════════════════════════════════════════════════════════════╝");
        }

        private void CmdInfo()
        {
            Console.WriteLine("\n" + new string('═', 60));
            Console.WriteLine("ИНФОРМАЦИЯ О КОЛЛЕКЦИИ");
            Console.WriteLine(new string('═', 60));
            Console.WriteLine($"Тип коллекции:        LinkedList<Book>");
            Console.WriteLine($"Дата инициализации:   {_collection.InitDate:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"Количество элементов: {_collection.Count}");
            Console.WriteLine($"Файл данных:          {_filename}");
            Console.WriteLine(new string('═', 60) + "\n");
        }

        private void CmdShow()
        {
            if (_collection.Count == 0)
            {
                Console.WriteLine("⚠️ Коллекция пуста");
                return;
            }

            Console.WriteLine("\n" + new string('═', 80));
            Console.WriteLine("СПИСОК КНИГ");
            Console.WriteLine(new string('═', 80));

            int i = 1;
            foreach (var book in _collection)
            {
                Console.WriteLine($"{i++}. {book}");
            }

            Console.WriteLine(new string('═', 80) + "\n");
        }

        private Book InputBook(int? bookId = null)
        {
            try
            {
                Console.WriteLine("\n--- Ввод данных книги ---");

                Console.Write("Название (обязательно): ");
                var title = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(title))
                {
                    Console.WriteLine("✗ Название не может быть пустым");
                    return null;
                }

                Console.Write("Автор (обязательно): ");
                var author = Console.ReadLine()?.Trim();
                if (string.IsNullOrEmpty(author))
                {
                    Console.WriteLine("✗ Автор не может быть пустым");
                    return null;
                }

                int year;
                while (true)
                {
                    Console.Write("Год издания: ");
                    var yearInput = Console.ReadLine()?.Trim();

                    if (string.IsNullOrEmpty(yearInput))
                    {
                        year = 2000;
                        break;
                    }

                    if (int.TryParse(yearInput, out year))
                    {
                        if (year < 0 || year > DateTime.Now.Year)
                        {
                            Console.WriteLine($"✗ Год должен быть от 0 до {DateTime.Now.Year}");
                            continue;
                        }
                        break;
                    }
                    Console.WriteLine("✗ Некорректный формат года");
                }

                int pages;
                while (true)
                {
                    Console.Write("Количество страниц (Enter для 0): ");
                    var pagesInput = Console.ReadLine()?.Trim();

                    if (string.IsNullOrEmpty(pagesInput))
                    {
                        pages = 0;
                        break;
                    }

                    if (int.TryParse(pagesInput, out pages))
                    {
                        if (pages < 0)
                        {
                            Console.WriteLine("✗ Количество страниц не может быть отрицательным");
                            continue;
                        }
                        break;
                    }
                    Console.WriteLine("✗ Некорректный формат");
                }

                Console.WriteLine($"\nДоступные жанры: {string.Join(", ", Enum.GetNames(typeof(Genre)))}");
                Console.Write("Жанр (Enter для Fiction): ");
                var genreInput = Console.ReadLine()?.Trim();

                Genre genre = Genre.Fiction;
                if (!string.IsNullOrEmpty(genreInput))
                {
                    if (!Enum.TryParse(genreInput, true, out genre))
                    {
                        Console.WriteLine($"⚠️ Жанр '{genreInput}' не найден, используется Fiction");
                        genre = Genre.Fiction;
                    }
                }

                if (bookId.HasValue)
                {
                    return new Book(bookId.Value, title, author, year, pages, genre, DateTime.Now);
                }
                else
                {
                    return new Book(title, author, year, pages, genre);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Ошибка ввода: {ex.Message}");
                return null;
            }
        }

        private void CmdInsert()
        {
            var book = InputBook();
            if (book != null)
            {
                _collection.InsertSorted(book);
                Console.WriteLine($"✓ Книга добавлена с ID: {book.Id}");
                BookJsonSerializer.SaveToFile(_collection, _filename);
            }
        }

        private void CmdUpdate(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("✗ Использование: update <id>");
                return;
            }

            if (!int.TryParse(args[0], out int bookId))
            {
                Console.WriteLine("✗ ID должен быть числом");
                return;
            }

            var node = _collection.FindById(bookId);
            if (node == null)
            {
                Console.WriteLine($"✗ Книга с ID {bookId} не найдена");
                return;
            }

            Console.WriteLine($"\nТекущие данные: {node.Data}");
            var newBook = InputBook(bookId);

            if (newBook != null)
            {
                node.Data = newBook;
                Console.WriteLine($"✓ Книга с ID {bookId} обновлена");
                BookJsonSerializer.SaveToFile(_collection, _filename);
            }
        }

        private void CmdRemoveKey(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("✗ Использование: remove_key <id>");
                return;
            }

            if (!int.TryParse(args[0], out int bookId))
            {
                Console.WriteLine("✗ ID должен быть числом");
                return;
            }

            if (_collection.RemoveById(bookId))
            {
                Console.WriteLine($"✓ Книга с ID {bookId} удалена");
                BookJsonSerializer.SaveToFile(_collection, _filename);
            }
            else
            {
                Console.WriteLine($"✗ Книга с ID {bookId} не найдена");
            }
        }

        private void CmdClear()
        {
            Console.Write("⚠️ Вы уверены, что хотите очистить всю коллекцию? (yes/no): ");
            var confirm = Console.ReadLine()?.Trim().ToLower();

            if (confirm == "yes" || confirm == "y" || confirm == "да")
            {
                _collection.Clear();
                Console.WriteLine("✓ Коллекция очищена");
                BookJsonSerializer.SaveToFile(_collection, _filename);
            }
            else
            {
                Console.WriteLine("Отменено");
            }
        }

        private void CmdReplaceIfLower(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("✗ Использование: replace_if_lower <id>");
                return;
            }

            if (!int.TryParse(args[0], out int bookId))
            {
                Console.WriteLine("✗ ID должен быть числом");
                return;
            }

            var node = _collection.FindById(bookId);
            if (node == null)
            {
                Console.WriteLine($"✗ Книга с ID {bookId} не найдена");
                return;
            }

            Console.WriteLine($"\nТекущая книга: {node.Data}");
            Console.WriteLine("Введите данные новой книги:");

            var newBook = InputBook(bookId);
            if (newBook != null)
            {
                if (newBook.Year < node.Data.Year)
                {
                    var oldYear = node.Data.Year;
                    node.Data = newBook;
                    Console.WriteLine($"✓ Книга заменена (год {newBook.Year} < {oldYear})");
                    BookJsonSerializer.SaveToFile(_collection, _filename);
                }
                else
                {
                    Console.WriteLine($"⚠️ Замена не выполнена (год {newBook.Year} >= {node.Data.Year})");
                }
            }
        }

        private void CmdFilterYear(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("✗ Использование: filter_year <год>");
                return;
            }

            if (!int.TryParse(args[0], out int year))
            {
                Console.WriteLine("✗ Год должен быть числом");
                return;
            }

            var found = _collection.Where(b => b.Year == year).ToList();

            if (found.Any())
            {
                Console.WriteLine($"\n📚 Книги {year} года ({found.Count}):");
                foreach (var book in found)
                {
                    Console.WriteLine($"  • {book}");
                }
            }
            else
            {
                Console.WriteLine($"⚠️ Книги {year} года не найдены");
            }
        }

        private void CmdFilterAuthor(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("✗ Использование: filter_author <автор>");
                return;
            }

            var author = string.Join(" ", args);
            var found = _collection.Where(b => b.Author.Contains(author, StringComparison.OrdinalIgnoreCase)).ToList();

            if (found.Any())
            {
                Console.WriteLine($"\n📚 Книги автора '{author}' ({found.Count}):");
                foreach (var book in found)
                {
                    Console.WriteLine($"  • {book}");
                }
            }
            else
            {
                Console.WriteLine($"⚠️ Книги автора '{author}' не найдены");
            }
        }

        private void CmdFilterGenre(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("✗ Использование: filter_genre <жанр>");
                return;
            }

            var genreStr = string.Join(" ", args);
            var found = _collection.Where(b => b.Genre.ToString().Contains(genreStr, StringComparison.OrdinalIgnoreCase)).ToList();

            if (found.Any())
            {
                Console.WriteLine($"\n📚 Книги жанра '{genreStr}' ({found.Count}):");
                foreach (var book in found)
                {
                    Console.WriteLine($"  • {book}");
                }
            }
            else
            {
                Console.WriteLine($"⚠️ Книги жанра '{genreStr}' не найдены");
            }
        }

        private void CmdGroupByYear()
        {
            if (_collection.Count == 0)
            {
                Console.WriteLine("⚠️ Коллекция пуста");
                return;
            }

            var groups = _collection.GroupBy(b => b.Year).OrderBy(g => g.Key);

            Console.WriteLine("\n" + new string('═', 80));
            Console.WriteLine("ГРУППИРОВКА ПО ГОДУ");
            Console.WriteLine(new string('═', 80));

            foreach (var group in groups)
            {
                Console.WriteLine($"\n📅 {group.Key} год ({group.Count()} книг):");
                foreach (var book in group)
                {
                    Console.WriteLine($"  • {book}");
                }
            }

            Console.WriteLine(new string('═', 80) + "\n");
        }

        private void CmdGroupByAuthor()
        {
            if (_collection.Count == 0)
            {
                Console.WriteLine("⚠️ Коллекция пуста");
                return;
            }

            var groups = _collection.GroupBy(b => b.Author).OrderBy(g => g.Key);

            Console.WriteLine("\n" + new string('═', 80));
            Console.WriteLine("ГРУППИРОВКА ПО АВТОРУ");
            Console.WriteLine(new string('═', 80));

            foreach (var group in groups)
            {
                Console.WriteLine($"\n✍️  {group.Key} ({group.Count()} книг):");
                foreach (var book in group)
                {
                    Console.WriteLine($"  • {book}");
                }
            }

            Console.WriteLine(new string('═', 80) + "\n");
        }

        private void CmdGroupByGenre()
        {
            if (_collection.Count == 0)
            {
                Console.WriteLine("⚠️ Коллекция пуста");
                return;
            }

            var groups = _collection.GroupBy(b => b.Genre).OrderBy(g => g.Key);

            Console.WriteLine("\n" + new string('═', 80));
            Console.WriteLine("ГРУППИРОВКА ПО ЖАНРУ");
            Console.WriteLine(new string('═', 80));

            foreach (var group in groups)
            {
                Console.WriteLine($"\n📖 {group.Key} ({group.Count()} книг):");
                foreach (var book in group)
                {
                    Console.WriteLine($"  • {book}");
                }
            }

            Console.WriteLine(new string('═', 80) + "\n");
        }

        private void CmdExecuteScript(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("✗ Использование: execute_script <имя_файла>");
                return;
            }

            var scriptFile = args[0];

            if (!File.Exists(scriptFile))
            {
                Console.WriteLine($"✗ Файл {scriptFile} не найден");
                return;
            }

            try
            {
                var lines = File.ReadAllLines(scriptFile);

                Console.WriteLine($"\n▶️ Выполнение скрипта: {scriptFile}");

                for (int i = 0; i < lines.Length; i++)
                {
                    var line = lines[i].Trim();

                    if (string.IsNullOrEmpty(line) || line.StartsWith("#"))
                        continue;

                    Console.WriteLine($"\n[{i + 1}] {line}");
                    ProcessCommand(line);
                }

                Console.WriteLine($"\n✓ Скрипт выполнен");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Ошибка выполнения скрипта: {ex.Message}");
            }
        }

        private bool CmdExit()
        {
            Console.Write("Сохранить изменения перед выходом? (yes/no): ");
            var confirm = Console.ReadLine()?.Trim().ToLower();

            if (confirm == "yes" || confirm == "y" || confirm == "да")
            {
                BookJsonSerializer.SaveToFile(_collection, _filename);
            }

            Console.WriteLine("\n👋 До свидания!\n");
            return false;
        }
    }
}



