
using System;

namespace LibraryManager
{
    public enum Genre
    {
        Fiction,
        NonFiction,
        Science,
        Fantasy,
        Biography,
        History,
        Poetry,
        Mystery,
        Romance,
        Thriller
    }

    [Serializable]
    public class Book : IComparable<Book>
    {
        private static int _idCounter = 1;

        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public int Pages { get; set; }
        public Genre Genre { get; set; }
        public DateTime CreatedAt { get; set; }

        public Book()
        {
            Id = _idCounter++;
            CreatedAt = DateTime.Now;
        }

        public Book(string title, string author, int year, int pages, Genre genre)
        {
            Id = _idCounter++;
            Title = title;
            Author = author;
            Year = year;
            Pages = pages;
            Genre = genre;
            CreatedAt = DateTime.Now;
        }

        public Book(int id, string title, string author, int year, int pages, Genre genre, DateTime createdAt)
        {
            Id = id;
            Title = title;
            Author = author;
            Year = year;
            Pages = pages;
            Genre = genre;
            CreatedAt = createdAt;

            if (id >= _idCounter)
                _idCounter = id + 1;
        }

        public int CompareTo(Book other)
        {
            if (other == null) return 1;
            return string.Compare(Title, other.Title, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"[ID: {Id}] \"{Title}\" - {Author} ({Year}), {Pages} стр., Жанр: {Genre}";
        }

        public Book Clone(int? newId = null)
        {
            return new Book(
                newId ?? Id,
                Title,
                Author,
                Year,
                Pages,
                Genre,
                CreatedAt
            );
        }
    }
}
