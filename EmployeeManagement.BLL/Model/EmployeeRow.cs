using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.BLL.Model
{
    public class EmployeeRow
    {
        public int id {  get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
        public int Salary { get; set; }
    }
}
