using _3_Lab_dto.Dtos;
using AutoMapper;

namespace _3_Lab_dto.MapConfig
{
    public class MapperConfig:Profile
    {
        public MapperConfig()
        {
            CreateMap<Student, StudentDto>().AfterMap((std, stdDto) =>
            {
                stdDto.Id = std.StId;
                stdDto.FirstName = std.StFname;
                stdDto.LastName = std.StLname;
                stdDto.Address = std.StAddress;
                stdDto.Age = std.StAge;
                stdDto.DeptNum = std.DeptId;
                stdDto.supervisorId = std.StSuper;
            }).ReverseMap();

            //CreateMap<StudentDto, Student>().AfterMap((stdDto, std) =>
            //{
            //    std.StId = stdDto.Id;
            //    std.StFname = stdDto.FirstName;
            //    std.StLname = stdDto.LastName;
            //    stdDto.Address = std.StAddress;
            //    std.StAge = stdDto.Age;
            //    std.DeptId = stdDto.DeptNum;
            //    std.StSuper = stdDto.supervisorId;
            //}).ReverseMap();
        }
    }
}
