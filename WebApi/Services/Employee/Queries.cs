using Microsoft.Data.SqlClient;
using System.Data;
using WebApi.Models;

namespace WebApi.Services.Employee
{
    public class Queries
    {
        public static (string, List<SqlParameter>) Insert(WebApi.Models.Employee employee)
        {
            string procedure = @$"dbo.usp_CreateEmployee";

            List<SqlParameter> parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter("@Firstname", SqlDbType.NVarChar, 100)
            {
                Value = employee.firstName ?? (object)DBNull.Value
            });

            parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100)
            {
                Value = employee.lastName ?? (object)DBNull.Value
            });

            parameters.Add(new SqlParameter("@DPI", SqlDbType.BigInt)
            {
                Value = (object?)employee.dpi ?? DBNull.Value
            });

            parameters.Add(new SqlParameter("@BirthDate", SqlDbType.Date, 100)
            {
                Value = (object)employee.birthdate ?? DBNull.Value
            });

            parameters.Add(new SqlParameter("@Gender", SqlDbType.NVarChar, 8)
            {
                Value = employee.gender ?? (object)DBNull.Value
            });

            parameters.Add(new SqlParameter("@HireDate", SqlDbType.Date, 100)
            {
                Value = (object)employee.hireDate ?? DBNull.Value
            });

            parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 8)
            {
                Value = employee.status ?? (object)DBNull.Value
            });

            parameters.Add(new SqlParameter("@Nit", SqlDbType.NVarChar, 20)
            {
                Value = employee.nit ?? (object)DBNull.Value
            });

            parameters.Add(new SqlParameter("@Address", SqlDbType.NVarChar, 255)
            {
                Value = employee.address ?? (object)DBNull.Value
            });

            parameters.Add(new SqlParameter("@DepartmentID", SqlDbType.Int)
            {
                Value = (object?)employee.departmentId ?? DBNull.Value
            });

            return (procedure, parameters);
        }

        public static (string, List<SqlParameter>) Update(WebApi.DTO.UpdateEmployee employee)
        {
            string procedure = @$"dbo.usp_UpdateEmployee";

            List<SqlParameter> parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter("@EmployeeID", SqlDbType.Int)
            {
                Value = (object?)employee.employeeId ?? DBNull.Value
            });

            parameters.Add(new SqlParameter("@Firstname", SqlDbType.NVarChar, 100)
            {
                Value = employee.firstName ?? (object)DBNull.Value
            });

            parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100)
            {
                Value = employee.lastName ?? (object)DBNull.Value
            });

            parameters.Add(new SqlParameter("@DPI", SqlDbType.BigInt)
            {
                Value = (object?)employee.dpi ?? DBNull.Value
            });

            parameters.Add(new SqlParameter("@BirthDate", SqlDbType.Date, 100)
            {
                Value = (object)employee.birthdate ?? DBNull.Value
            });

            parameters.Add(new SqlParameter("@Gender", SqlDbType.NVarChar, 8)
            {
                Value = employee.gender ?? (object)DBNull.Value
            });

            parameters.Add(new SqlParameter("@HireDate", SqlDbType.Date, 100)
            {
                Value = (object)employee.hireDate ?? DBNull.Value
            });

            parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 8)
            {
                Value = employee.status ?? (object)DBNull.Value
            });

            parameters.Add(new SqlParameter("@Nit", SqlDbType.NVarChar, 20)
            {
                Value = employee.nit ?? (object)DBNull.Value
            });

            parameters.Add(new SqlParameter("@Address", SqlDbType.NVarChar, 255)
            {
                Value = employee.address ?? (object)DBNull.Value
            });

            parameters.Add(new SqlParameter("@DepartmentID", SqlDbType.Int)
            {
                Value = (object?)employee.departmentId ?? DBNull.Value
            });

            return (procedure, parameters);
        }

        public static (string, List<SqlParameter>) GetById(int employeeId)
        {
            string procedure = @$"dbo.usp_GetEmployeesById";

            List<SqlParameter> parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter("@EmployeeID", SqlDbType.Int)
            {
                Value = (object?)employeeId ?? DBNull.Value
            });

            return (procedure, parameters);
        }

        public static (string, List<SqlParameter>) GetAll(string? departmentId, string? status, string? startDate, string? endDate)
        {
            string query = @$"SELECT 
                e.EmployeeID,
                e.FirstName,
                e.LastName,
                e.DPI,
                e.BirthDate,
                DATEDIFF(YEAR, e.BirthDate, GETDATE()) 
                    - CASE 
                        WHEN DATEADD(YEAR, DATEDIFF(YEAR, e.BirthDate, GETDATE()), e.BirthDate) > GETDATE() THEN 1 
                        ELSE 0 
                      END AS Age,
                e.HireDate,
                e.Gender,
                e.NIT,
                e.Address,
                e.Status,
                DATEDIFF(YEAR, e.HireDate, GETDATE()) AS Antiguedad,
                d.Name AS DepartmentName,
                d.Status AS DepartmentStatus
                FROM Employees e
                INNER JOIN Departments d ON e.DepartmentID = d.DepartmentID
                WHERE (@DepartmentID IS NULL OR e.DepartmentID = @DepartmentID)
                  AND (@Status IS NULL OR e.Status = @Status)
                  AND (@FechaInicio IS NULL OR e.HireDate >= @FechaInicio)
                  AND (@FechaFin IS NULL OR e.HireDate <= @FechaFin)
                ORDER BY e.EmployeeID DESC, e.HireDate DESC";

            List<SqlParameter> parameters = new List<SqlParameter>();

            parameters.Add(new SqlParameter("@DepartmentID", SqlDbType.Int)
            {
                Value = (object?)departmentId ?? DBNull.Value
            });

            parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 8)
            {
                Value = status ?? (object)DBNull.Value
            });

            parameters.Add(new SqlParameter("@FechaInicio", SqlDbType.Date, 100)
            {
                Value = startDate ?? (object)DBNull.Value
            });

            parameters.Add(new SqlParameter("@FechaFin", SqlDbType.Date, 100)
            {
                Value = endDate ?? (object)DBNull.Value
            });

            return (query, parameters);
        }

    }
}
