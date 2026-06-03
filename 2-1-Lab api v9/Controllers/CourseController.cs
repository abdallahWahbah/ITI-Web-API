using _2_Lab_v9.Models;
using _2_Lab_v9.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _2_Lab_v9.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        CourseRepo courseRepo;
        public CourseController(CourseRepo _courseRepo)
        {
            courseRepo = _courseRepo;
        }
        [HttpGet]
        public IActionResult get()
        {
            List<Course> courses = courseRepo.GetAll();
            if (courses != null) return Ok(courses);
            return NotFound();
        }
        [HttpGet("{id:int}")]
        public IActionResult getById(int id)
        {
            Course course = courseRepo.GetById(id);
            if (course == null) return NotFound();
            return Ok(course);
        }
        [HttpGet("{name:alpha}")]
        public IActionResult couseByName(string name)
        {
            Course course = courseRepo.GetByName(name);
            if (course == null) return NotFound();
            return Ok(course);
        }
        [HttpPost]
        public IActionResult post(Course crs)
        {
            if (crs == null) return BadRequest();
            if(!ModelState.IsValid) return BadRequest(ModelState);

            courseRepo.Add(crs);
            courseRepo.Save();

            return Ok(crs);
        }
        [HttpPut("{id}")]
        public IActionResult put(int id, Course crs)
        {
            if (crs == null) return BadRequest();
            if (crs.Id != id) return NotFound();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            courseRepo.Edit(crs);
            courseRepo.Save();

            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult deleteCourse(int id)
        {
            Course crs = courseRepo.GetById(id);
            if (crs == null) return NotFound();

            courseRepo.Remove(crs);
            courseRepo.Save();

            List<Course> courses = courseRepo.GetAll();
            return Ok(courses);
        }
    }
}
