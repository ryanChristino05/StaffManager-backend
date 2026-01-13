using System;
using System.Collections.Generic;
using System.Text;

namespace StaffManagerDomain.Models
{
    public class Presence
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public DateTime? HeureArrivee { get; set; }
        public DateTime? HeureDepart { get; set; }

        public Employee? Employee { get; set; }
    }
}
