using _3_Lab_dto.Repos;
using _3_Lab_dto.UnitOfWorks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _3_Lab_dto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentDepartmentController : ControllerBase
    {
        UnitOfWork unit;
        public StudentDepartmentController(UnitOfWork _unit)
        {
            unit = _unit;
        }
        [HttpGet]
        public IActionResult Add(Student s)
        {
            unit.departmentRepo.Add(s.Dept);
            return Ok();
        }
    }
}
