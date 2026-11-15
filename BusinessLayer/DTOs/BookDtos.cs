using System;

namespace BusinessLayer.DTOs
{
    public class BookDto
    {
        public Guid BookId { get; set; }
        public string ISBN { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int AvailableCopies { get; set; }
        public bool IsAvailable => AvailableCopies > 0;
    }

    public class CreateBookDto
    {
        public string ISBN { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int AvailableCopies { get; set; } = 1;
    }
}
