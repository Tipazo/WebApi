using Microsoft.AspNetCore.Http.HttpResults;
using System.Numerics;

namespace WebApi.Models
{
    public class Employee
    {
        public required string firstName { get; set; }
        public required string lastName { get; set; }
        public required long dpi { get; set; }
        public required DateOnly birthdate { get; set; }
        public required string gender { get; set; }
        public required DateOnly hireDate { get; set; }
        public required string status { get; set; } = "Active";
        public string? nit { get; set; } = null;
        public string? address { get; set; } = null;
        public required int departmentId { get; set; } 
    }
}