using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SqlRelationShips.Models;

namespace SqlRelationShips.Controllers
{
    public class CourseController : Controller
    {
        private readonly AppDbContext _context;

        public CourseController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Course/
        public async Task<IActionResult> Index()
        {
            var courses = await _context.Courses
                .Include(c => c.StudentCourses)
                .ThenInclude(sc => sc.Student)
                .ToListAsync();

            return View(courses);
        }

        // GET: /Course/Create
        public IActionResult Create()
        {
            ViewBag.Students = _context.Students.ToList();
            return View();
        }

        // POST: /Course/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course course, int[] selectedStudents)
        {
           
                _context.Courses.Add(course);
                await _context.SaveChangesAsync();

                // Add selected students to the course
                foreach (var studentId in selectedStudents)
                {
                    _context.StudentCourses.Add(new StudentCourse
                    {
                        StudentId = studentId,
                        CourseId = course.CourseId
                    });
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            

            //ViewBag.Students = _context.Students.ToList();
            //return View(course);
        }

        // GET: /Course/Details/{id}
        public async Task<IActionResult> Details(int id)
        {
            var course = await _context.Courses
                .Include(c => c.StudentCourses)
                .ThenInclude(sc => sc.Student)
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course == null)
                return NotFound();

            return View(course);
        }

        // GET: /Course/Delete/{id}
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                return NotFound();

            return View(course);
        }

        // POST: /Course/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses
                .Include(c => c.StudentCourses)
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course != null)
            {
                _context.StudentCourses.RemoveRange(course.StudentCourses);
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
