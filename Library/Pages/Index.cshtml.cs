using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static Library.Services.BookServices;

namespace Library.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IBookService _bookService;

        public IndexModel(IBookService bookService)
        {
            _bookService = bookService;
        }

        public List<Library.Models.Book> Books { get; set; } = new();
        public string SearchQuery { get; set; }

        public void OnGet(string search)
        {
            SearchQuery = search;

            if (string.IsNullOrEmpty(search))
            {
                Books = _bookService.GetAllBooks();
            }
            else
            {
                Books = _bookService.SearchBooks(search);
            }
        }
    }
}
