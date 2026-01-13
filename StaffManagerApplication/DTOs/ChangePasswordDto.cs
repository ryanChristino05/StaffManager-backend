using System;
using System.Collections.Generic;
using System.Text;

namespace StaffManagerApplication.DTOs
{
    public class ChangePasswordDto
    {
        public string OldPassword { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
    }
}
