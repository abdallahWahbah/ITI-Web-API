using _1_API_Basics.Dto;
using _1_API_Basics.Models;
using _1_API_Basics.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _1_API_Basics.Controllers
{
    [Route("api/[controller]")] // Resource URL: api/Employee
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        EmployeeRepo employeeRepo;
        public EmployeeController(EmployeeRepo _employeeRepo)
        {
            employeeRepo = _employeeRepo;
        }

        // api/Employee    "GET"
        [HttpGet]
        public IActionResult GetAll()
        {
            List<Employee> emps = employeeRepo.GellAllEmployees();
            return Ok(emps);
        }
        //[HttpGet]
        //[Route("{id}")] // concat with the controller route >>> "/api/Employee/{id}" >>> if you started with "/" it will overrid (ignore) the controller route, it will be "/{id}"
        //// simpler
        [HttpGet("{id:int}")] // "/api/Employee/{id}"     "GET"
        // if you need multiple params >>> [HttpGet("{name}/{age}")]
        public IActionResult GetById(int id)
        { 
            // if the param is primitive type >>> the model binder will search for it in the route parameter or query string
            // if the param is cocmplex >>> the model binder will search for it in the request body (Read Edit action singature)
            Employee emp = employeeRepo.GetEmployeeById(id);
            return Ok(emp);
        }
        [HttpGet("{name:alpha}")] // /api/Employee/Abdallah >>> "alpha" = "string"
        public IActionResult GetByName(string name)
        {
            Employee emp = employeeRepo.GetEmployeeByName(name);
            return Ok(emp);
        }
        [HttpGet("EmpDeptDTO/{id}")]    // /api/Employee/EmpDeptDTO/1    "GET"
        //  we use "EmpNameDeptNameDto" in "GetEmployeeByIdWithDept" method in EmployeeRepo
        public IActionResult GetEmpWithDept(int id)
        {
            EmpNameDeptNameDto emp = employeeRepo.GetEmployeeByIdWithDept(id);
            return Ok(emp);
        }

        [HttpPost] // /api/Employee   "POST"
        public IActionResult Add(Employee newEmp)
        {
            if (ModelState.IsValid)
            {
                employeeRepo.AddEmployee(newEmp);
                employeeRepo.Save();
                return Created("http://localhost:5186/api/employee/" + newEmp.Id, newEmp); // return location(url) and obj 
                // url will be in "Response headers" in "Location" property, return obj will be in "Response body"
            }
            return BadRequest(ModelState);
        }

        [HttpPut("{empId}")] // /api/Employee/1    "PUT"
        public IActionResult Edit([FromRoute]int empId, [FromBody]Employee emp)
        {
            if (ModelState.IsValid)
            {
                Employee currentEmp = employeeRepo.GetEmployeeById(empId);
                if (currentEmp == null) return NotFound();

                currentEmp.Name = emp.Name;
                currentEmp.Salary = emp.Salary;
                currentEmp.Address = emp.Address;
                currentEmp.Age = emp.Age;

                employeeRepo.UpdateEmployee(currentEmp);
                employeeRepo.Save();

                return StatusCode(StatusCodes.Status204NoContent); // done but no content to return
            }
            return BadRequest(ModelState);
        }
        [HttpDelete("{id}")] // /api/Employee/1   "Delete"
        public IActionResult Delete([FromRoute]int id)
        {
            Employee emp = employeeRepo.GetEmployeeById(id);
            if (emp == null) return NotFound();

            employeeRepo.DeleteEmployee(emp);
            employeeRepo.Save();

            return StatusCode(StatusCodes.Status204NoContent);
        }
    }
}
