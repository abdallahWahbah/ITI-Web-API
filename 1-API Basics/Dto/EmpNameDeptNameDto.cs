namespace _1_API_Basics.Dto
{
        // "DTO" Data transfer Object:
        // 1- to hide the main structure of the DB from the consumer
        // 2- to reach the navigation properties
        // 3- to return only what the consumer want (ex: name and adress not, not the entire object)
        ////// the same concept of "view model"
        
    public class EmpNameDeptNameDto 
    {
        public int Id { get; set; }
        public string EmpName { get; set; }
        public string DeptName { get; set; }
    }
    public class DeptWithEmployeeNamesDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<EmpIdNameDto> EmpNames { get; set; } = new List<EmpIdNameDto>();
    }
    public class EmpIdNameDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
