using _3_Lab_dto.Dtos;
using _3_Lab_dto.Repos;
using _3_Lab_dto.UnitOfWorks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _3_Lab_dto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        //GenericRepo<Department> departmentRepo;
        UnitOfWork Unit;
        public DepartmentController(UnitOfWork unit)
        {
            //departmentRepo = _departmentRepo;
            Unit = unit;
        }

        [HttpGet]
        [EndpointSummary("Get All Departments")]
        [EndpointDescription("Get all departments from the DB blablablablablabla")]
        [ProducesResponseType(typeof(DeptDto), 200)]
        public IActionResult get()
        {
            List<Department> depts = Unit.departmentRepo.GetAll();
            List<DeptDto> departments = depts.Select(dept => new DeptDto()
            {
                Id = dept.DeptId,
                DeptName = dept.DeptName,
                DeptDesc = dept.DeptDesc,
                DeptLocation = dept.DeptLocation,
                DeptManager = dept.DeptManager,
                ManagerHiredate = dept.ManagerHiredate
            })
                .ToList();
            return Ok(departments);
        }
        [HttpGet("{id:int}")]
        [EndpointSummary("Get One Deparment By Id")]
        [ProducesResponseType(typeof(DeptDto), 200)]
        public IActionResult get(int id)
        {
            Department dept = Unit.departmentRepo.GetOne(id);
            DeptDto deptDto = new DeptDto()
            {
                Id = dept.DeptId,
                DeptName = dept.DeptName,
                DeptDesc = dept.DeptDesc,
                DeptLocation = dept.DeptLocation,
                DeptManager = dept.DeptManager,
                ManagerHiredate = dept.ManagerHiredate
            };
            return Ok(deptDto);
        }
        [HttpGet("{deptName:alpha}")]
        [EndpointSummary("Get Dept by name")]
        [ProducesResponseType(typeof(DeptDto), 200)]
        public IActionResult get(string deptName)
        {
            Department dept = Unit.departmentRepo.GetDeptByName(deptName);
            DeptDto deptDto = new DeptDto()
            {
                Id = dept.DeptId,
                DeptName = dept.DeptName,
                DeptDesc = dept.DeptDesc,
                DeptLocation = dept.DeptLocation,
                DeptManager = dept.DeptManager,
                ManagerHiredate = dept.ManagerHiredate
            };
            return Ok(deptDto);
        }
        [HttpGet("std_num/{deptName}")]
        [EndpointSummary("Get Dept with num of students")]
        [ProducesResponseType(typeof(DeptWithStdNumDto), 200)]
        public IActionResult get(int x, string deptName)
        {
            Department dept = Unit.departmentRepo.GetDeptWithNumOfStd(deptName);
            DeptWithStdNumDto department = new DeptWithStdNumDto()
            {
                Id = dept.DeptId,
                DeptName = dept.DeptName,
                StdNum = dept.Students.Count()
            };
            return Ok(department);
        }
        [HttpGet("pagination")]
        public IActionResult get(int pageNum, int pageSize)
        {
            if (pageNum <= 0 || pageSize <= 0)
                return BadRequest("pageNum and pageSize must be greater than zero.");

            List<Department> depts = Unit.departmentRepo.GetAll();
            List<DeptDto> deptsDto = depts.Select(dept => new DeptDto()
            {
                Id = dept.DeptId,
                DeptName = dept.DeptName,
                DeptDesc = dept.DeptDesc,
                DeptLocation = dept.DeptLocation,
                DeptManager = dept.DeptManager,
                ManagerHiredate = dept.ManagerHiredate
            }).ToList();

            int totalCount = depts.Count();
            int totalPages = (int)Math.Ceiling((decimal)totalCount / pageSize);

            deptsDto = deptsDto.Skip((pageNum - 1) * pageSize).Take(pageSize).ToList();
            return Ok(deptsDto);
        }
        [HttpPost]
        public IActionResult post(DeptDto deptDto)
        {
            if (deptDto == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            Department dept = new Department()
            {
                DeptId = deptDto.Id,
                DeptName = deptDto.DeptName,
                DeptDesc = deptDto.DeptDesc,
                DeptLocation = deptDto.DeptLocation,
                DeptManager = deptDto.DeptManager,
                ManagerHiredate = deptDto.ManagerHiredate
            };

            Unit.departmentRepo.Add(dept);
            Unit.Save();
            return Ok(dept);
        }
        [HttpPut("{id}")]
        public IActionResult put(int id, DeptDto deptDto)
        {
            if (deptDto == null) return BadRequest();
            if (deptDto.Id != id) return NotFound();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            Department dept = new Department()
            {
                DeptId = deptDto.Id,
                DeptName = deptDto.DeptName,
                DeptDesc = deptDto.DeptDesc,
                DeptLocation = deptDto.DeptLocation,
                DeptManager = deptDto.DeptManager,
                ManagerHiredate = deptDto.ManagerHiredate
            };

            Unit.departmentRepo.Edit(dept);
            Unit.Save();

            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult delete(int id)
        {
            Department dept = Unit.departmentRepo.GetOne(id);
            if (dept == null) return NotFound();

            Unit.departmentRepo.Remove(dept);
            Unit.Save();

            return NoContent();
        }
    }
}
