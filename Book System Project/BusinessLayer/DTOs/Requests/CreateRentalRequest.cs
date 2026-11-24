using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BusinessLayer.DTOs.Requests
{
    public class CreateRentalRequest
    {
        [Required]
        public Guid BookId { get; set; }
        public Guid MemberId { get; set; }

    }
}
