using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using WebApi.DTO;

namespace WebApi.Services.Department
{
    public static class Queries
    {
        public static (string, List<SqlParameter>) Insert(string name, string status)
        {
            string procedure = @$"dbo.usp_CreateDepartment";

            List<SqlParameter> parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar, 100)
            {
                Value = name ?? (object)DBNull.Value
            });

            parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 8)
            {
                Value = status ?? (object)DBNull.Value
            });

            return (procedure, parameters);
        }

        public static (string, List<SqlParameter>) Update(UpdateDepartment departamentDto)
        {
            string procedure = @$"dbo.usp_UpdateDepartment";

            List<SqlParameter> parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter("@DepartmentId", SqlDbType.Int)
            {
                Value = (object?)departamentDto.DepartmentId ?? DBNull.Value
            });

            parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar, 100)
            {
                Value = departamentDto.Name ?? (object)DBNull.Value
            });

            parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 8)
            {
                Value = departamentDto.Status ?? (object)DBNull.Value
            });

            return (procedure, parameters);
        }

        public static (string, List<SqlParameter>) GetById(int departmentId)
        {
            string procedure = @$"dbo.usp_GetDepartmentsById";

            List<SqlParameter> parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter("@DepartmentId", SqlDbType.Int)
            {
                Value = (object?)departmentId ?? DBNull.Value
            });

            return (procedure, parameters);
        }

        public static (string, List<SqlParameter>) DisableEmployeesByDepartment(int departmentId)
        {
            string procedure = @$"dbo.usp_DisableEmployeesByDepartment";

            List<SqlParameter> parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter("@DepartmentId", SqlDbType.Int)
            {
                Value = (object?)departmentId ?? DBNull.Value
            });

            return (procedure, parameters);
        }

        public static (string, List<SqlParameter>) GetAll(string status)
        {
            string query = @$"Select * from Departments";
            if (!string.IsNullOrEmpty(status))
            {
                query = @"SELECT * FROM Departments WHERE Status = @Status";
            }

            List<SqlParameter> parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 8)
            {
                Value = status ?? (object)DBNull.Value
            });

            return (query, parameters);
        }
    }
}
