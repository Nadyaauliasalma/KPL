using System.Text.Json;
using Books.Models;
using Microsoft.Extensions.Logging;     

namespace Books.Services
{
    public class BookServices
    {
        private static BookServices _instance;
        private static readonly object _lock = new object();
        private readonly string _filePath = "books.json";

        private BookServices() { }

        public static BookServices Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new BookServices();
                        }
                    }
                }
                return _instance;
            }
        }

        private List<Book> ReadFile()
        {
            if (!File.Exists(_filePath))
                return new List<Book>();
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
        }
        private void WriteFile(List<Book> data)
        {
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(_filePath, json);
        }

        public List<Book> GetAll()
        {
            return ReadFile();
        }
        public Book? GetById(int id)
        {
            var books = ReadFile();
            return books.FirstOrDefault(b => b.Id == id);
        }

        public Book Add(Book newBook)
        {
            var books = ReadFile();
            if (books.Any(b => b.Id == newBook.Id))
                throw new InvalidOperationException("Buku dengan ID tersebut sudah ada.");
            books.Add(newBook);
            WriteFile(books);
            return newBook;
        }

        public bool Update(int id, Book updatedBook)
        {
            var books = ReadFile();
            var index = books.FindIndex(b => b.Id == id);
            if (index == -1)
                return false;
            books[index] = updatedBook;
            WriteFile(books);
            return true;
        }

        public bool Delete(int id) {
            var books = ReadFile();
            var bookToRemove = books.FirstOrDefault(b => b.Id == id);
            if (bookToRemove == null)
                return false;
            books.Remove(bookToRemove);
            WriteFile(books);
            return true;
        }

        public List<Book> GetByAuthor(string author)
        {
            var books = ReadFile();
            return books.Where(b => b.Penulis.Equals(author, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Book> GetByTitle(string title)
        {
            var books = ReadFile();
            return books.Where(b => b.Judul.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        public List<Book> Getbyid(string id)
        {
            var books = ReadFile();
            return books.Where(b => b.Id.ToString().Equals(id, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}
