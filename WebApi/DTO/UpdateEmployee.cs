namespace WebApi.DTO
{
    public class UpdateEmployee
    {
        public required int employeeId { get; set; } 
        public required string firstName { get; set; }
        public required string lastName { get; set; }
        public required long dpi { get; set; }
        public required DateOnly birthdate { get; set; }
        public required string gender { get; set; }
        public required DateOnly hireDate { get; set; }
        public required string status { get; set; }
        public string? nit { get; set; } = null;
        public string? address { get; set; } = null;
        public required int departmentId { get; set; }
    }
}
