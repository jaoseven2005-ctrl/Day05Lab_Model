using Microsoft.AspNetCore.Mvc;
using Day05Lab_model.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Day05Lab_model.Controllers
{
    public class EmployeesController : Controller
    {
        private static List<Employee> employee = new List<Employee>
        {
            new Employee { Id = 1, FullName="Nguyen Van Thanh", Gender="Male", Phone="08888888888", Email="a@gmail.com", Salary=10000, Status=true },
            new Employee { Id = 2, FullName="Do Huy Toan", Gender="Male", Phone="0123456789", Email="b@gmail.com", Salary=5000, Status=false },
            new Employee { Id = 3, FullName="Nguyen Van Ha", Gender="Male", Phone="0987654321", Email="c@gmail.com", Salary=12000, Status=true },
            new Employee { Id = 4, FullName="Nguyen Thi hong", Gender="Female", Phone="011111111", Email="d@gmail.com", Salary=8000, Status=false }
        };
        public IActionResult Index()
        {
            return View(employee);
        }
        public IActionResult Details(int id)
        {
            var emp = employee.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();
            return View(emp);
        }
    }
}
