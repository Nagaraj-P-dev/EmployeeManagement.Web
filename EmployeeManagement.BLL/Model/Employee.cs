using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.BLL.Model
{
    internal class Employee
    {
        public string Code {  get; set; }
        public string Name { get; set; }
        public string Phone {  get; set; }
        public string Gender {  get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Address { get; set; }
        public DateTime DOB {  get; set; }
        public decimal Salary {  get; set; }

    }
}
