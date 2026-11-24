using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BusinessLayer.DTOs.Responses
{
    public class BookResponse
    {
        public Guid BookId { get; set; }
        public string ISBN { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int AvailableCopies { get; set; }
        public bool IsAvailable { get; set; }
    }
}
