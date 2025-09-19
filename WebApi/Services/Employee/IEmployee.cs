using WebApi.DTO;
using WebApi.Models;

namespace WebApi.Services.Employee
{
    public interface IEmployee
    {
        public Object Insert(WebApi.Models.Employee employee);

        public Object Update(UpdateEmployee employeeDto);
        public Object GetByID(int employeeId);

        public Object GetAll(string? departmentId, string? status, string? startDate, string? endDate);
    }
}
