
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LibraryManager
{
    public class BookData
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public int Pages { get; set; }
        public string Genre { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class LibraryData
    {
        public MetadataInfo Metadata { get; set; }
        public List<BookData> Books { get; set; }
    }

    public class MetadataInfo
    {
        public DateTime Created { get; set; }
        public int TotalBooks { get; set; }
    }

    public static class BookJsonSerializer
    {
        private static JsonSerializerOptions GetOptions()
        {
            return new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        public static void SaveToFile(BookLinkedList collection, string filename)
        {
            try
            {
                var data = new LibraryData
                {
                    Metadata = new MetadataInfo
                    {
                        Created = collection.InitDate,
                        TotalBooks = collection.Count
                    },
                    Books = new List<BookData>()
                };

                foreach (var book in collection)
                {
                    data.Books.Add(new BookData
                    {
                        Id = book.Id,
                        Title = book.Title,
                        Author = book.Author,
                        Year = book.Year,
                        Pages = book.Pages,
                        Genre = book.Genre.ToString(),
                        CreatedAt = book.CreatedAt
                    });
                }

                var json = JsonSerializer.Serialize(data, GetOptions());
                File.WriteAllText(filename, json);

                Console.WriteLine($"✓ Коллекция сохранена в файл {filename}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Ошибка при сохранении: {ex.Message}");
            }
        }

        public static void LoadFromFile(BookLinkedList collection, string filename)
        {
            try
            {
                if (!File.Exists(filename))
                {
                    Console.WriteLine($"⚠️ Файл {filename} не найден. Создана новая коллекция.");
                    return;
                }

                var json = File.ReadAllText(filename);
                var data = JsonSerializer.Deserialize<LibraryData>(json, GetOptions());

                if (data?.Books != null)
                {
                    foreach (var bookData in data.Books)
                    {
                        Genre genre;
                        if (!Enum.TryParse(bookData.Genre, out genre))
                            genre = Genre.Fiction;

                        var book = new Book(
                            bookData.Id,
                            bookData.Title,
                            bookData.Author,
                            bookData.Year,
                            bookData.Pages,
                            genre,
                            bookData.CreatedAt
                        );

                        collection.Add(book);
                    }

                    Console.WriteLine($"✓ Загружено {collection.Count} книг(и) из файла {filename}");
                }
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"✗ Ошибка чтения JSON: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Ошибка при загрузке файла: {ex.Message}");
            }
        }
    }
}

