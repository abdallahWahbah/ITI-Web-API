using _3_Lab_dto.Dtos;
using Microsoft.EntityFrameworkCore;

namespace _3_Lab_dto.Repos
{
    public class DepartmentRepo
    {
        ItiContext dbContext;
        public DepartmentRepo(ItiContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public List<DeptDto> GetAllDepartments()
        {
            return dbContext.Departments
                .Select(dept => new DeptDto()
                {
                    Id = dept.DeptId,
                    DeptName = dept.DeptName,
                    DeptDesc = dept.DeptDesc,
                    DeptLocation = dept.DeptLocation,
                    DeptManager = dept.DeptManager,
                    ManagerHiredate = dept.ManagerHiredate
                })
                .ToList();
        }
        public DeptDto GetDepartment(int id)
        {
            var dept = dbContext.Departments.FirstOrDefault(dept => dept.DeptId== id);

            return new DeptDto()
            {
                Id = dept.DeptId,
                DeptName = dept.DeptName,
                DeptDesc = dept.DeptDesc,
                DeptLocation = dept.DeptLocation,
                DeptManager = dept.DeptManager,
                ManagerHiredate = dept.ManagerHiredate
            };
        }
        public DeptDto GetDepartmentByName(string name)
        {
            Department dept = dbContext.Departments.FirstOrDefault(dept => dept.DeptName == name);
            return new DeptDto()
            {
                Id = dept.DeptId,
                DeptName = dept.DeptName,
                DeptDesc = dept.DeptDesc,
                DeptLocation = dept.DeptLocation,
                DeptManager = dept.DeptManager,
                ManagerHiredate = dept.ManagerHiredate
            };
        }
        public Department GetDepartmentModel(int id)
        {
            return dbContext.Departments.Find(id);
        }
        //public DeptWithStdNum GetDeptWithNumOfStd(string deptName)
        //{
        //    Department dept = dbContext.Departments.Where(dept => dept.DeptName == deptName).Include(dept => dept.Students).FirstOrDefault();
        //    return new DeptWithStdNum()
        //    {
        //        Id = dept.DeptId,
        //        DeptName = dept.DeptName,
        //        StdNum = dept.Students.Count()
        //    };
        //}
        public DeptDto AddDepartment(DeptDto dept)
        {
            dbContext.Departments.Add(new Department()
            {
                DeptId = dept.Id,
                DeptName = dept.DeptName,
                DeptDesc = dept.DeptDesc,
                DeptLocation = dept.DeptLocation,
                DeptManager = dept.DeptManager,
                ManagerHiredate = dept.ManagerHiredate
            });
            return dept;
        }
        public DeptDto Edit(DeptDto dept)
        {
            Department newDept = new Department()
            {
                DeptId = dept.Id,
                DeptName = dept.DeptName,
                DeptDesc = dept.DeptDesc,
                DeptLocation = dept.DeptLocation,
                DeptManager = dept.DeptManager,
                ManagerHiredate = dept.ManagerHiredate
            };
            dbContext.Departments.Update(newDept);
            return dept;
        }
        public void Remove(Department dept)
        {
            dbContext.Departments.Remove(dept);
        }
        public int Save()
        {
            return dbContext.SaveChanges();
        }
    }
}
