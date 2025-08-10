using Microsoft.AspNetCore.Mvc;
using EmployeeManagement.Models;
using System.Diagnostics;
using EmployeeManagement.Data;
using EmployeeManagement.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;

namespace EmployeeManagement.Controllers
{
    public class LoginController : Controller
    {

        private readonly EmployeeMgtContext _dbcontext;

        public LoginController(EmployeeMgtContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

    
        

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _dbcontext.Userlogins.FirstOrDefault(u => u.UserName == model.Username);

                if (user != null && user.Password == model.Password)
                {
                    HttpContext.Session.SetString("UserName", user.UserName);
                    HttpContext.Session.SetInt32("Role", user.Role ?? 0);
                    HttpContext.Session.SetInt32("UserId", user.UserId);

                    if (user.Role == 1) // Admin Role
                    {
                       
                        return RedirectToAction("EmployeeDetails", "Employee");
                    }
                    else if (user.Role == 2) // Employee Role
                    {
                        //return RedirectToAction("AssignLoginCredentials", "Employee");
                        return RedirectToAction("Profiles", "Employee");
                    }
                   
                }
                ModelState.AddModelError("", "Invalid login credentials.");
            }
            return View(model);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.SignOutAsync();
            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Login");
        }


        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }
    }
}
