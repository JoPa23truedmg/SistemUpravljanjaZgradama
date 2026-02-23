using System;
using System.Collections.Generic;
using System.Text;

namespace BuildingManager.Shared.Models
{
    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Lozinka { get; set; } = string.Empty;
    }
}
