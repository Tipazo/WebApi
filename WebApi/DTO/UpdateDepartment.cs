namespace WebApi.DTO
{
    public class UpdateDepartment
    {
        public required int DepartmentId { get; set; }
        public required string Name { get; set; } = "";
        public required string Status { get; set; } = "";
    }
}
