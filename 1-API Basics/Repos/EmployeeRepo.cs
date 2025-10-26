using _1_API_Basics.DAL;
using _1_API_Basics.Dto;
using _1_API_Basics.Models;
using Microsoft.EntityFrameworkCore;

namespace _1_API_Basics.Repos
{
    public class EmployeeRepo
    {
        ITIDbContext dbContext;
        public EmployeeRepo(ITIDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public List<Employee> GellAllEmployees()
        {
            return dbContext.Employees.ToList();
        }
        public Employee GetEmployeeById(int id)
        {
            return dbContext.Employees.FirstOrDefault(emp => emp.Id == id);
        }
        public EmpNameDeptNameDto GetEmployeeByIdWithDept(int empId)
        {
            Employee emp = dbContext.Employees.Include(e => e.Department).FirstOrDefault(emp => emp.Id == empId);
            EmpNameDeptNameDto myDto = new EmpNameDeptNameDto();
            myDto.Id = emp.Id;
            myDto.EmpName = emp.Name;
            myDto.DeptName = emp.Department.Name;
            return myDto;
        }
        public Employee GetEmployeeByName(string name)
        {
            return dbContext.Employees.FirstOrDefault(emp => emp.Name == name);
        }
        public Employee AddEmployee(Employee emp)
        {
            dbContext.Employees.Add(emp);
            return emp;
        }
        public Employee UpdateEmployee(Employee emp)
        {
            dbContext.Employees.Update(emp);
            return emp;
        }
        public void DeleteEmployee(Employee emp)
        {
            dbContext.Employees.Remove(emp);
        }
        public int Save()
        {
            return dbContext.SaveChanges();
        }
    }
}
