using _3_Lab_dto.Dtos;
using _3_Lab_dto.Repos;
using _3_Lab_dto.UnitOfWorks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace _3_Lab_dto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        //GenericRepo<Student> studentRepo;
        UnitOfWork Unit;
        public StudentController(UnitOfWork unit)
        {
            //studentRepo = _studentRepo;
            Unit = unit;
        }

        [HttpGet]
        public IActionResult get()
        {
            var students = Unit.studentRepo.GetAll();
            List<StudentDto> studentsDto = students.Select(s => new StudentDto
            {
                Id = s.StId,
                FirstName = s.StFname,
                LastName = s.StLname,
                Address = s.StAddress,
                Age = s.StAge,
                DeptNum = s.DeptId,
                supervisorId = s.StSuper
            }).ToList();
            return Ok(studentsDto);
        }
        [HttpGet("{id}")]
        public IActionResult get(int id)
        {
            Student s = Unit.studentRepo.GetOne(id);
            StudentDto stdDto = new StudentDto
            {
                Id = s.StId,
                FirstName = s.StFname,
                LastName = s.StLname,
                Address = s.StAddress,
                Age = s.StAge,
                DeptNum = s.DeptId,
                supervisorId = s.StSuper
            };
            return Ok(stdDto);
        }
        [HttpGet("dept_supervisor/{id}")]
        public IActionResult get(int id, string name)
        {
            Student e = Unit.studentRepo.GetStudentWithDeptName(id);
            StdDeptNameSuperName stdDeptNameSuperName = new StdDeptNameSuperName()
            {
                Id = e.StId,
                FirstName = e.StFname,
                DeptName = e.Dept.DeptName,
                SupervisorName = Unit.studentRepo.GetOne(e.StSuper).StFname
            };
            return Ok(stdDeptNameSuperName);
        }
        [HttpPost]
        public IActionResult post(StudentDto student)
        {
            if (student == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            Student std = new Student()
            {
                StId = student.Id,
                StFname = student.FirstName,
                StLname = student.LastName,
                StAddress = student.Address,
                StAge = student.Age,
                DeptId = student.DeptNum,
                StSuper = student.supervisorId
            };

            Unit.studentRepo.Add(std);
            Unit.Save();

            return Ok(std);
        }
        [HttpPut("{id}")]
        public IActionResult put(int id, StudentDto stdDto)
        {
            if (stdDto == null) return BadRequest();
            if (stdDto.Id != id) return NotFound();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            Student std = new Student()
            {
                StId = stdDto.Id,
                StFname = stdDto.FirstName,
                StLname = stdDto.LastName,
                StAddress = stdDto.Address,
                StAge = stdDto.Age,
                DeptId = stdDto.DeptNum,
                StSuper = stdDto.supervisorId
            };

            Unit.studentRepo.Edit(std);
            Unit.Save();

            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult delete(int id)
        {
            Student std = Unit.studentRepo.GetOne(id);
            if (std == null) return NotFound();

            Unit.studentRepo.Remove(std);
            Unit.Save();

            return NoContent();
        }
    }
}
