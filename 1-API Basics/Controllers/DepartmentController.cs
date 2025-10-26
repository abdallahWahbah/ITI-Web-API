using _1_API_Basics.Dto;
using _1_API_Basics.Repos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace _1_API_Basics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // try it on postman
    public class DepartmentController : ControllerBase
    {
        DepartmentRepo deptRepo;
        public DepartmentController(DepartmentRepo _deptRepo)
        {
            deptRepo = _deptRepo;
        }

        [HttpGet("{id}")] //  /api/Department/1
        public IActionResult GetDeptWithEmps(int id)
        {
            DeptWithEmployeeNamesDto myDto = deptRepo.GetDeptWithEmpNames(id);
            return Ok(myDto);
            //return Ok();
        }
    }
}
