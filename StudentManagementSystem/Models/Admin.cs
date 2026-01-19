using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem.Models
{
    public class Admin : User
    {
        public int AdminId { get; set; }
        public string FullName { get; set; }
    }
}
