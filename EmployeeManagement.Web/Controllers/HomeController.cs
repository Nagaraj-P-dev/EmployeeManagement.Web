using EmployeeManagement.BLL;
using EmployeeManagement.BLL.Model;
using Microsoft.AspNetCore.Mvc;


namespace EmployeeManagement.Web.Controllers
{
    public class HomeController : Controller
    {

        private readonly EmployeeService employeeService;

        public HomeController(IConfiguration configuration)
        {
            string connection = configuration.GetConnectionString("DBConnection");
            employeeService = new EmployeeService(connection);
        }
        [HttpPost]
        public IActionResult SaveEmployee(Employee employee)
        {
            try
            {

                int result = employeeService.SaveEmployee(employee);

                if (result > 0)
                {
                    return Json(new { success = true, message = "Employee saved successfully" });
                }
                return Json(new { success = true, message = "Employee not saved" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.ToString()
                });
            }
        }

        public IActionResult Index()
        {
            List<EmployeeRow> employees = new List<EmployeeRow>();

            for (int i = 1; i <= 10; i++)
            {
                employees.Add(new EmployeeRow
                {
                    id = i,
                    Name = "Employee " + i,
                    Role = "Developer",
                    Salary = 500 + (i * 100)
                });
            }
            ViewBag.EmployeeRows=employees;
            return View();
        }
    }


}