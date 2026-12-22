using EmployeeManagement.DAL;
using EmployeeManagement.BLL.Model;

namespace EmployeeManagement.BLL
{
    public class EmployeeService
    {
        private readonly EmployeeDAL employeeDAL;

        public EmployeeService(string connection)
        {
            employeeDAL = new EmployeeDAL(connection);
        }

        public int SaveEmployee(Employee employee)
        {
            {
                return employeeDAL.InsertEmployee(employee.Code, employee.Name,
                    employee.Phone, employee.Gender, employee.Email, employee.Role, employee.Address,
                    employee.DOB, employee.Salary);

            }

        }
    }
}
