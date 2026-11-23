using System;

namespace DataAccessLayer.Entitiies{
    public class Book{
        public Guid BookId { get; set; }
        public string ISBN { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int AvailableCopies { get; set; }
    }
}
