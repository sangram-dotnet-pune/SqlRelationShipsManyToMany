using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SqlRelationShips.Models;

namespace SqlRelationShips.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _context.Students
                .Include(s => s.StudentCourses)
                .ThenInclude(sc => sc.Course)
                .ToListAsync();

            return View(students);
        }

        public IActionResult Create()
        {
            ViewBag.Courses = _context.Courses.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student student, int[] selectedCourses)
        {
           
                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                foreach (var courseId in selectedCourses)
                {
                    _context.StudentCourses.Add(new StudentCourse
                    {
                        StudentId = student.StudentId,
                        CourseId = courseId
                    });
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            

            //ViewBag.Courses = _context.Courses.ToList();
            //return View(student);
        }
    }

}
