using System;
using System.Collections.Generic;
using System.Text;

namespace StaffManagerApplication.DTOs
{
    public class PresenceResponseDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public DateTime? HeureArrivee { get; set; }
        public DateTime? HeureDepart { get; set; }

        public int EmployeeId { get; set; }
        public string Nom { get; set; } = null!;
        public string Prenom { get; set; } = null!;
        public string Poste { get; set; } = null!;
    }

}
