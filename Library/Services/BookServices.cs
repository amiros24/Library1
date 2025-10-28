using Library.Models;
using System.Collections.Generic;
using System.Linq;

namespace Library.Services
{
    public class BookServices
    {
        public interface IBookService
        {
            List<Book> GetAllBooks();
            Book GetBookById(int id);
            List<Book> SearchBooks(string searchTerm);
        }

        public class BookService : IBookService
        {
            private readonly List<Book> _books = new()
        {
            new Book
            {
                Id = 1,
                Title = "Ведьмак: Последнее желание",
                Author = "Анджей Сапковский",
                Description = "Геральт из Ривии, ведьмак, убивающий монстров за деньги, странствует по Континенту в поисках работы. Но в мире, где люди зачастую оказываются куда страшнее чудовищ, простые заказы могут привести к неожиданным последствиям.",
                Genre = "Фэнтези",
                Year = 1993,
                Pages = 288,
                Language = "Русский",
                CoverImage = "/images/witcher.PNG",
                IsAvailable = true
            },
            new Book
            {
                Id = 2,
                Title = "Метро 2033",
                Author = "Дмитрий Глуховский",
                Description = "Постъядерный ад Москвы. Выжившие прячутся в метро, которое становится последним пристанищем человечества.",
                Genre = "Постапокалипсис",
                Year = 2005,
                Pages = 384,
                Language = "Русский",
                CoverImage = "/images/metro.jpg",
                IsAvailable = true
            },
            new Book
            {
                Id = 3,
                Title = "Преступление и наказание",
                Author = "Фёдор Достоевский",
                Description = "Родион Раскольников, бывший студент, живущий в крайней нищете в Санкт-Петербурге, разрабатывает теорию о 'тварях дрожащих' и 'право имеющих'.",
                Genre = "Классика",
                Year = 1866,
                Pages = 551,
                Language = "Русский",
                CoverImage = "/images/prestuplenie.jpg",
                IsAvailable = false
            },
            new Book
            {
                Id = 4,
                Title = "Мастер и Маргарита",
                Author = "Михаил Булгаков",
                Description = "Мистический роман, в котором переплетаются несколько сюжетных линий: визит дьявола в Москву 1930-х годов, история любви Мастера и Маргариты.",
                Genre = "Классика",
                Year = 1967,
                Pages = 480,
                Language = "Русский",
                CoverImage = "/images/master.jpg",
                IsAvailable = true
            },
            new Book
            {
                Id = 5,
                Title = "Атлант расправил плечи",
                Author = "Айн Рэнд",
                Description = "Антиутопия о мире, где творческие люди и предприниматели начинают исчезать, протестуя против растущего контроля государства.",
                Genre = "Философский роман",
                Year = 1957,
                Pages = 1168,
                Language = "Русский",
                CoverImage = "/images/atlant.jpeg",
                IsAvailable = true
            }
        };

            public List<Book> GetAllBooks() => _books;

            public Book GetBookById(int id) => _books.FirstOrDefault(b => b.Id == id);

            public List<Book> SearchBooks(string searchTerm)
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                    return _books;

                return _books.Where(b =>
                    b.Title.Contains(searchTerm, System.StringComparison.OrdinalIgnoreCase) ||
                    b.Author.Contains(searchTerm, System.StringComparison.OrdinalIgnoreCase) ||
                    b.Genre.Contains(searchTerm, System.StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }
        }
    }
}
