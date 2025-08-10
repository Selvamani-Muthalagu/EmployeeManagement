using EmployeeManagement.Data;
using EmployeeManagement.Entity;
using EmployeeManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeMgtContext _dbcontext;

        public EmployeeController(EmployeeMgtContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        [HttpGet]
        public IActionResult EmployeeDetails()
        {
            var employees = _dbcontext.Employees.ToList();
            return View(employees);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            if (_dbcontext.Employees.Any(e => e.Email == employee.Email))
            {
                ModelState.AddModelError("Email", "Email already exists.");
            }

            if (ModelState.IsValid)
            {
                _dbcontext.Employees.Add(employee);
                _dbcontext.SaveChanges();
                return RedirectToAction("EmployeeDetails", "Employee");
            }

            return View(employee);
        }

        public IActionResult Edit(int id)
        {
            var employee = _dbcontext.Employees.FirstOrDefault(e => e.EmployeeId == id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, EmployeeModel employee)
        {

            if (id != employee.EmployeeId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingEmployee = _dbcontext.Employees.FirstOrDefault(e => e.EmployeeId == id);
                if (existingEmployee != null)
                {
                    existingEmployee.FirstName = employee.FirstName;
                    existingEmployee.LastName = employee.LastName;
                    existingEmployee.Email = employee.Email;
                    existingEmployee.Phone = employee.Phone;
                    existingEmployee.Department = employee.Department;
                    existingEmployee.Designation = employee.Designation;
                    _dbcontext.SaveChanges();
                }
                return RedirectToAction("EmployeeDetails", "Employee");
            }
            return View(employee);
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            var employee = _dbcontext.Employees.FirstOrDefault(e => e.EmployeeId == id);
            if (employee != null)
            {
                _dbcontext.Employees.Remove(employee);
                _dbcontext.SaveChanges();
            }
            return RedirectToAction("EmployeeDetails", "Employee");
        }

        [HttpGet]
        public IActionResult AssignToCredentials(int employeeId)
        {
            var login = _dbcontext.Userlogins.FirstOrDefault(u => u.EmployeeId == employeeId);

            if (login == null)
            {
                return NotFound("Login credentials not found for this employee.");
            }
            ViewBag.RoleList = new List<SelectListItem>
            {
           new SelectListItem { Text = "Admin", Value = "1" },
           new SelectListItem { Text = "Employee", Value = "2" }
         };
            return View(login);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AssignToCredentials(Userlogin updatedLogin)
        {
            if (ModelState.IsValid)
            {
                var login = _dbcontext.Userlogins.FirstOrDefault(u => u.UserId == updatedLogin.UserId);

                if (login == null)
                {
                    return NotFound("Login record not found.");
                }

                login.UserName = updatedLogin.UserName;
                login.Email = updatedLogin.Email;
                login.Password = updatedLogin.Password;
                login.Role = updatedLogin.Role;
                login.RoleName = updatedLogin.RoleName;

                _dbcontext.SaveChanges();

                return RedirectToAction("EmployeeDetails"); 
            }

            return View(updatedLogin); 
        }



        [HttpGet]
        public IActionResult Profiles()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Login");
            }

            var user = _dbcontext.Userlogins.FirstOrDefault(u => u.UserId == userId);
            if (user == null || user.EmployeeId == null)
            {
                return RedirectToAction("Login", "Login");
            }

            var employee = _dbcontext.Employees.FirstOrDefault(e => e.EmployeeId == user.EmployeeId);
            if (employee == null)
            {
                return NotFound("Employee profile not found.");
            }

            return View(employee);
        }

    }
}
