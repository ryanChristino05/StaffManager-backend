using System;
using System.Collections.Generic;
using System.Text;

namespace StaffManagerApplication.DTOs
{
    public class EmployeeDto
    {
        public int Id { get; set; }

        public string Nom { get; set; } = null!;
        public string Prenom { get; set; } = null!;
        public string Poste { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Telephone { get; set; } = null!;
        public int ServiceId { get; set; }
        public string Role { get; set; } = "Employe";

        public string ServiceNom { get; set; } = null!;
    }
}
