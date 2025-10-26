using _1_API_Basics.DAL;
using _1_API_Basics.Dto;
using _1_API_Basics.Models;
using Microsoft.EntityFrameworkCore;

namespace _1_API_Basics.Repos
{
    public class DepartmentRepo
    {
        ITIDbContext dbContext;
        public DepartmentRepo(ITIDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public DeptWithEmployeeNamesDto GetDeptWithEmpNames(int id)
        {
            Department deptModel = dbContext.Departments.Include(d => d.Employees).FirstOrDefault(e => e.Id == id);
            DeptWithEmployeeNamesDto myDto = new DeptWithEmployeeNamesDto();
            myDto.Id = deptModel.Id;
            myDto.Name = deptModel.Name;
            foreach(var item in deptModel.Employees)
            {
                myDto.EmpNames.Add(new EmpIdNameDto() { Id = item.Id, Name = item.Name });
            }

            return myDto;
        }
    }
}
