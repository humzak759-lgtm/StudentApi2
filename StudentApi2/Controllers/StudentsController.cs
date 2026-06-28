using Microsoft.AspNetCore.Mvc;
using StudentApi2.Models;
using StudentApi2.Models.Entities;

namespace StudentApi2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        //Ek variable banaya jo database se baat karega.
        private readonly AppDbContext _context;

        //Jab Controller banega to ASP.NET automatically AppDbContext dega.
        public StudentsController(AppDbContext context)
        {
            //Jo database connection mila hai usay _context me store kar do.
            _context = context;
        }

        [HttpGet]
        public IActionResult GetStudent()
        {
            var students = _context.Students.ToList();
            return Ok(students);
        }

        [HttpPost]
        public IActionResult AddStudent (Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();

            return Ok(student);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student updatedstudent)
        {
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }

            student.Name = updatedstudent.Name;
            student.Age = updatedstudent.Age;
            student.Course = updatedstudent.Course;

            _context.SaveChanges();

            return Ok(student);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent (int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            _context.Students.Remove(student);
            _context.SaveChanges();
            return Ok("student delete succesfully");
        }
    }
}

