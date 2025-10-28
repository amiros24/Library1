using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static Library.Services.BookServices;

namespace Library.Pages
{
    public class BookModel : PageModel
    {
        private readonly IBookService _bookService;

        public BookModel(IBookService bookService)
        {
            _bookService = bookService;
        }

        public Library.Models.Book Book { get; set; }

        public IActionResult OnGet(int id)
        {
            Book = _bookService.GetBookById(id);

            if (Book == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
