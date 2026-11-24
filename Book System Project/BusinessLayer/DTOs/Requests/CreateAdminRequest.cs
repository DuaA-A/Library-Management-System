using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BusinessLayer.DTOs.Requests
{
    public class CreateAdminRequest
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

    }
}
