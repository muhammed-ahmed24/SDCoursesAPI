using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SDCoursesAPI.Data;
using SDCoursesAPI.Entities;

namespace SDCoursesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly SDDbContext _context;

        // Dependency Injection
        public CourseController(SDDbContext context)
        {
            _context = context;
        }

        // 1- Get All Courses
        // GET: /api/Course
        [HttpGet]
        public IActionResult get()
        {
            List<Course> courses = _context.Courses.ToList();

            if (courses.Count > 0)
            {
                return Ok(courses);
            }

            return NotFound();
        }

        // 2- Get Course By Id
        // GET: /api/Course/1
        [HttpGet("{id:int}")]
        public IActionResult getById(int id)
        {
            Course? course = _context.Courses
                .FirstOrDefault(C => C.Id == id);

            if (course != null)
            {
                return Ok(course);
            }

            return NotFound();
        }

        // 3- Get Course By Name
        // GET: /api/Course/ByName/Backend
        [HttpGet("ByName/{name}")]
        public IActionResult couseByName(string name)
        {
            Course? course = _context.Courses
                .FirstOrDefault(C => C.Crs_name == name);

            if (course != null)
            {
                return Ok(course);
            }

            return NotFound();
        }

        // 4- Add Course
        // POST: /api/Course
        [HttpPost]
        public IActionResult post([FromBody] Course? course)
        {
            if (course == null)
            {
                return BadRequest();
            }

            _context.Courses.Add(course);
            _context.SaveChanges();

            return CreatedAtAction(
                nameof(getById),
                new { id = course.Id },
                course);
        }

        // 5- Update Course
        // PUT: /api/Course/1
        [HttpPut("{id:int}")]
        public IActionResult put(int id, [FromBody] Course? course)
        {
            if (course == null)
            {
                return BadRequest();
            }

            if (id != course.Id)
            {
                return BadRequest();
            }

            Course? OldCourse = _context.Courses
                .FirstOrDefault(C => C.Id == id);

            if (OldCourse == null)
            {
                return NotFound();
            }

            OldCourse.Crs_name = course.Crs_name;
            OldCourse.crs_desc = course.crs_desc;
            OldCourse.Duration = course.Duration;

            _context.SaveChanges();

            return NoContent();
        }

        // 6- Delete Course
        // DELETE: /api/Course/1
        [HttpDelete("{id:int}")]
        public IActionResult deleteCourse(int id)
        {
            Course? course = _context.Courses
                .FirstOrDefault(C => C.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            _context.Courses.Remove(course);
            _context.SaveChanges();

            List<Course> courses = _context.Courses.ToList();

            return Ok(courses);
        }
    }
}