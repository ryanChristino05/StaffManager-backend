using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace StaffManagerApplication.DTOs
{
    public class RegisterDto
    {
        public String Email { get; set; } = null!;
        public String Password { get; set; } = null!;
        public String Role { get; set; } = "Employe"; // "AdminRH" ou "Employe"
        public int? EmployeeId { get; set; }//lien vers Employee
    }
}
