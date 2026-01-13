using System;
using System.Collections.Generic;
using System.Text;

namespace StaffManagerApplication.DTOs
{
    public class AdminDashboardDto
    {
        public int TotalEmployees { get; set; }
        public int TotalServices { get; set; }
        public int PresentToday { get; set; }
        public int AbsentToday { get; set; }
    }
}
