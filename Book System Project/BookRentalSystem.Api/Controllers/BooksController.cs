using BusinessLayer.DTOs.Requests;
using BusinessLayer.DTOs.Responses;
using BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookRentalSystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly BookService _bookService;

        public BooksController(BookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var books = _bookService.GetAllBooks()
                .Select(b => new BookResponse
                {
                    BookId = b.BookId,
                    ISBN = b.ISBN,
                    Title = b.Title,
                    Author = b.Author,
                    AvailableCopies = b.AvailableCopies,
                    IsAvailable = b.AvailableCopies > 0
                });

            return Ok(books);
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetById(Guid id)
        {
            var book = _bookService.GetById(id);
            if (book == null)
                return NotFound(new { Message = $"Book with ID '{id}' was not found." });

            var response = new BookResponse
            {
                BookId = book.BookId,
                ISBN = book.ISBN,
                Title = book.Title,
                Author = book.Author,
                AvailableCopies = book.AvailableCopies,
                IsAvailable = book.AvailableCopies > 0
            };

            return Ok(response);
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? key)
        {
            var results = _bookService.SearchBooks(key ?? string.Empty)
                .Select(b => new BookResponse
                {
                    BookId = b.BookId,
                    ISBN = b.ISBN,
                    Title = b.Title,
                    Author = b.Author,
                    AvailableCopies = b.AvailableCopies,
                    IsAvailable = b.AvailableCopies > 0
                });

            return Ok(results);
        }

        [Authorize(Roles = "admin")]
        [HttpPost]
        public IActionResult Create([FromBody] CreateBookRequest request)
        {
            var result = _bookService.CreateBook(request.ISBN, request.Title, request.Author, request.AvailableCopies);
            if (!result.Success)
                return BadRequest(new { Message = result.Message });

            var response = new BookResponse
            {
                BookId = result.Book!.BookId,
                ISBN = result.Book.ISBN,
                Title = result.Book.Title,
                Author = result.Book.Author,
                AvailableCopies = result.Book.AvailableCopies,
                IsAvailable = result.Book.AvailableCopies > 0
            };

            return CreatedAtAction(nameof(GetById), new { id = response.BookId }, response);
        }
    }
}
