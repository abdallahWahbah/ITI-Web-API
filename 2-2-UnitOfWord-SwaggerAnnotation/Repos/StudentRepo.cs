using _3_Lab_dto.Dtos;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace _3_Lab_dto.Repos
{
    public class StudentRepo: IStudentRepo
    {
        ItiContext dbContext;
        IMapper Mapper { get; }
        public StudentRepo(ItiContext _dbContext, IMapper mapper)
        {
            dbContext = _dbContext;
            Mapper = mapper;
        }

        public List<StudentDto> GetAllStudents()
        {
            //return dbContext.Students
            //    .Select(std => new StudentDto()
            //    {
            //        Id = std.StId,
            //        FirstName = std.StFname,
            //        LastName = std.StLname,
            //        Address = std.StAddress,
            //        Age = std.StAge,
            //        DeptNum = std.DeptId,
            //        supervisorId = std.StSuper
            //    })
            //    .ToList();

            return this.Mapper.Map<List<StudentDto>>(dbContext.Students.ToList());
        }
        public StudentDto GetStudent(int id)
        {
            var std = dbContext.Students.FirstOrDefault(std => std.StId == id);

            //return new StudentDto()
            //{
            //    Id = std.StId,
            //    FirstName = std.StFname,
            //    LastName = std.StLname,
            //    Address = std.StAddress,
            //    Age = std.StAge,
            //    DeptNum = std.DeptId,
            //    supervisorId = std.StSuper
            //};
            return Mapper.Map<StudentDto>(std);
        }
        public StdDeptNameSuperName GetStudentWithDeptName(int id)
        {
            var std = dbContext.Students.Include(std => std.Dept)
                                        .Select(e => new StdDeptNameSuperName 
                                        { Id = e.StId, 
                                            FirstName = e.StFname, 
                                            DeptName = e.Dept.DeptName,
                                            SupervisorName = dbContext.Students
                                                            .Where(s => s.StId == e.StSuper)
                                                            .Select(s => s.StFname)
                                                            .FirstOrDefault()
                                        })
                                        .FirstOrDefault(std => std.Id == id);
            return std;
        }
        public Student GetStudentModel(int id)
        {
            return dbContext.Students.Find(id);
        }
        public StudentDto AddStudent(StudentDto student)
        {
            Student std = new Student()
            {
                //StId = student.Id,
                StFname = student.FirstName,
                StLname = student.LastName,
                StAddress = student.Address,
                StAge = student.Age,
                DeptId = student.DeptNum,
                StSuper = student.supervisorId
            };
            dbContext.Students.Add(std);
            return student;
        }
        public StudentDto Edit(StudentDto student)
        {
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
            dbContext.Students.Update(std);
            return student;
        }
        public void Remove(Student std)
        {
            dbContext.Students.Remove(std);
        }
        public void Save()
        {
            dbContext.SaveChanges();
        }

    }
}
