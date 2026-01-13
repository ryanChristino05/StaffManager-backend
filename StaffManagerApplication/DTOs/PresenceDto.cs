using System;
using System.Collections.Generic;
using System.Text;

namespace StaffManagerApplication.DTOs
{
    public class PresenceDto
    {
        public int EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public DateTime? HeureArrivee { get; set; }
        public DateTime? HeureDepart { get; set; }
    }
}
