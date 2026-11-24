using System;
using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs.Requests
{
    public class BorrowBookRequest
    {
        [Required]
        public Guid BookId { get; set; }

        [Required]
        public Guid UserId { get; set; }
    }
}
