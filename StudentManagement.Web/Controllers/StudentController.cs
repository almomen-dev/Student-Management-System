using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using StudentManagement.BLL.Services;
using StudentManagement.Model;

namespace StudentManagement.Web.Controllers
{
    public class StudentController : Controller
    {
        private readonly StudentServices _services;
        public StudentController(StudentServices services)
        {
            _services = services;
        }
        public IActionResult Index()
            
        {
            var students = _services.GetAllStudents();

            return View(students);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _services.AddStudent(student);
                return RedirectToAction(nameof(Index));


            }
            return View(student);
        }
    }
}
 