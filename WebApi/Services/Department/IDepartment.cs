using WebApi.DTO;

namespace WebApi.Services.Department
{
    public interface IDepartment
    {
        public Object Insert(string name, string status);
        public Object Update(UpdateDepartment departamentDto);
        public Object GetByID(int departamentId);
        public Object GetAll(string? status);
        public int DisableEmployeesByDepartment(int departamentId);
    }
}
