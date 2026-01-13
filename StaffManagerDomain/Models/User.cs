using System;
using System.Collections.Generic;
using System.Text;

namespace StaffManagerDomain.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!; // stocke le mot de passe hashé
        public string Role { get; set; } = "Employe"; // "AdminRH" ou "Employe"
        public int? EmployeeId { get; set; } // si ce user correspond à un employee
        public Employee? Employee { get; set; }
        public bool MustChangePassword { get; set; } = true;

        
    }
}
