using Microsoft.AspNetCore.Mvc;
using MvcUserProject.Data;
using MvcUserProject.Models;

namespace MvcUserProject.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /User
        public IActionResult Index()
        {
            var users = _context.Users.ToList();
            return View(users);
        }

        // GET: /User/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /User/Create
        [HttpPost]
        public IActionResult Create(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: /User/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /User/Login
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                return RedirectToAction("Plan", new { name = user.Name });
            }
            ViewBag.Error = "Invalid email or password";
            return View();
        }

        // GET: /User/Welcome
        public IActionResult Welcome(string name)
        {
            ViewBag.UserName = name;
            return View();
        }

        // GET: /User/Plan
        public IActionResult Plan(string name)
        {
            ViewBag.UserName = name;
            return View();
        }

        // GET: /User/CreateTestUser
        public IActionResult CreateTestUser()
        {
            var testUser = new User
            {
                Name = "Test User",
                Email = "test@email.com",
                Password = "password123"
            };
            _context.Users.Add(testUser);
            _context.SaveChanges();
            return Content("Test user created: test@email.com / password123");
        }

        // GET: /User/Update/5
        public IActionResult Update(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();
            return View(user);
        }

        // POST: /User/Update/5
        [HttpPost]
        public IActionResult Update(User user)
        {
            var existingUser = _context.Users.Find(user.Id);
            if (existingUser != null)
            {
                existingUser.Name = user.Name;
                existingUser.Email = user.Email;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // POST: /User/Delete/5
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // GET: /User/Logout
        public IActionResult Logout()
        {
            return RedirectToAction("Login");
        }

        // GET: /User/ForgotPassword
        public IActionResult ForgotPassword()
        {
            return View();
        }

        // POST: /User/ForgotPassword
        [HttpPost]
        public IActionResult ForgotPassword(string email)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user != null)
            {
                ViewBag.Password = user.Password;
                ViewBag.Message = $"Your password is: {user.Password}";
            }
            else
            {
                ViewBag.Error = "Email not found";
            }
            return View();
        }

        // GET: /User/ResetPassword
        public IActionResult ResetPassword(string token, string email)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.ResetToken == token && u.ResetTokenExpiry > DateTime.Now);
            if (user == null)
            {
                ViewBag.Error = "Invalid or expired reset link";
                return View("Login");
            }
            ViewBag.Token = token;
            ViewBag.Email = email;
            return View();
        }

        // POST: /User/ResetPassword
        [HttpPost]
        public IActionResult ResetPassword(string token, string email, string newPassword)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.ResetToken == token && u.ResetTokenExpiry > DateTime.Now);
            if (user != null)
            {
                user.Password = newPassword;
                user.ResetToken = null;
                user.ResetTokenExpiry = null;
                _context.SaveChanges();
                ViewBag.Success = "Password reset successfully. You can now login.";
                return View("Login");
            }
            ViewBag.Error = "Invalid or expired reset link";
            return View();
        }

        // GET: /User/ShowResetLink
        public IActionResult ShowResetLink(string email)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.ResetToken != null);
            if (user != null)
            {
                var resetLink = $"http://localhost:5000/User/ResetPassword?token={user.ResetToken}&email={user.Email}";
                ViewBag.ResetLink = resetLink;
                ViewBag.Email = email;
            }
            return View();
        }

        // GET: /User/ChangePassword/5
        public IActionResult ChangePassword(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();
            ViewBag.UserId = id;
            ViewBag.UserName = user.Name;
            return View();
        }

        // POST: /User/ChangePassword/5
        [HttpPost]
        public IActionResult ChangePassword(int id, string currentPassword, string newPassword, string confirmPassword)
        {
            var user = _context.Users.Find(id);
            
            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "New password and confirmation password do not match";
            }
            else if (user != null && user.Password == currentPassword)
            {
                user.Password = newPassword;
                _context.SaveChanges();
                ViewBag.Success = "Password changed successfully!";
            }
            else
            {
                ViewBag.Error = "Current password is incorrect";
            }
            
            ViewBag.UserId = id;
            ViewBag.UserName = user?.Name;
            return View();
        }
    }
}