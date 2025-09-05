using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SurveyBuilder.Data;
using SurveyBuilder.Models;
using System.Linq;

namespace SurveyBuilder.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // عرض صفحة تسجيل الدخول
        [HttpGet]
        public IActionResult Login() => View();

        // التحقق من بيانات المستخدم
        [HttpPost]
        public IActionResult Login(string Username, string Password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == Username && u.Password == Password);
            if (user != null)
            {
                HttpContext.Session.SetString("Username", user.Username);
                return RedirectToAction("Dashboard");
            }

            ViewBag.Error = "بيانات الدخول غير صحيحة";
            return View();
        }

        // عرض لوحة التحكم بعد تسجيل الدخول
        public IActionResult Dashboard()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login");

            ViewBag.Username = username;
            return View();
        }

        [HttpGet]
        public IActionResult CreateSurvey()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login");

            ViewBag.Username = username;
            return View();
        }

        [HttpPost]
        public IActionResult CreateSurvey(string Title, List<string> Questions)
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login");

            var survey = new Survey
            {
                Title = Title,
                OwnerUsername = username,
                Questions = Questions
            };

            _context.Surveys.Add(survey);
            _context.SaveChanges();

            return RedirectToAction("ViewSurvey", new { id = survey.Id });
        }

        public IActionResult ViewSurvey(int id)
        {
            var survey = _context.Surveys.FirstOrDefault(s => s.Id == id);
            if (survey == null)
                return NotFound();

            return View(survey);
        }

        [HttpPost]
        public IActionResult SubmitAnswers(SurveyResponse response)
        {
            foreach (var answer in response.Answers)
            {
                Console.WriteLine($"إجابة: {answer}");
            }

            return RedirectToAction("Thanks");
        }

        public IActionResult Thanks()
        {
            return View();
        }
    }
}