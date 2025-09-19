namespace WebApi.Models
{
    public class Department
    {
        public required string name { get; set; }
        public required string status { get; set; } = "Active";
    }
}
