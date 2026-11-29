using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SDCoursesAPI.Data;
using SDCoursesAPI.Dtos;
using SDCoursesAPI.Entities;

namespace SDCoursesAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly SDDbContext _context;

        public DepartmentController(SDDbContext context)
        {
            _context = context;
        }

        // Way 1: Custom Serialization
        [HttpGet("CountSerialization")]
        public IActionResult GetCountSerialization()
        {
            List<Department> depts = _context.Departments
                .Include(d => d.Courses)
                .ToList();

            return Ok(depts);
        }

        // Way 2: Using DTO
        [HttpGet("CountDTO")]
        public IActionResult GetCountDTO()
        {
            // Sources
            List<Department> depts = _context.Departments
                .Include(d => d.Courses)
                .ToList();

            // Destination
            List<DeptCourseCountDTO> results =
                new List<DeptCourseCountDTO>();

            // Manual Mapping
            foreach (var dept in depts)
            {
                DeptCourseCountDTO dto =
                    new DeptCourseCountDTO();

                dto.DepartmentName = dept.Name;
                dto.CoursesCount = dept.Courses.Count;

                results.Add(dto);
            }

            return Ok(results);
        }

        // Extra endpoint for adding departments
        [HttpPost]
        public IActionResult Add(Department department)
        {
            _context.Departments.Add(department);
            _context.SaveChanges();

            return Ok(new
            {
                id = department.stID,
                departmentName = department.Name
            });
        }
    }
}