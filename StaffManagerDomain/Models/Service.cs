using System;
using System.Collections.Generic;
using System.Text;

namespace StaffManagerDomain.Models
{
    public class Service
    {
        public int Id { get; set; }
        public string Nom { get; set; } = null!;
        public string Description { get; set; } = null!;

        public ICollection<Employee>? Employees { get; set; }
    }
}
