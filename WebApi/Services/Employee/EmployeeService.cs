using Microsoft.Data.SqlClient;
using System.Data;
using WebApi.DTO;
using WebApi.Helpers;
using WebApi.Models;

namespace WebApi.Services.Employee
{
    public class EmployeeService : IEmployee
    {
        private readonly ICommandExecute _factory;
        SqlServerParams sqlParams = new SqlServerParams();

        public EmployeeService(ICommandExecuteFactory factory)
        {
            _factory = factory.GetExecutor(Environment.GetEnvironmentVariable("DB_PROVIDER"));
            sqlParams.port = Int32.Parse(Environment.GetEnvironmentVariable("DB_PORT"));
            sqlParams.host = Environment.GetEnvironmentVariable("DB_HOST");
            sqlParams.user = Environment.GetEnvironmentVariable("DB_USER");
            sqlParams.password = Environment.GetEnvironmentVariable("DB_PASS");
            sqlParams.database = Environment.GetEnvironmentVariable("DB_DATABASE");
        }

        public Object Insert(WebApi.Models.Employee MEmployee)
        {
            (string procedure, List<SqlParameter> parameters) = Queries.Insert(MEmployee);

            string[,] tables = new string[,]
            {
                { "Table", "Employee" }
            };

            Object employee = new Object();

            DataSet? ds = _factory.ExecuteProcedure(procedure, parameters, sqlParams, tables);

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                var row = ds.Tables[0].Rows[0];
                employee = new
                {
                    DepartmentID = (int)row["DepartmentID"],
                    FirstName = row["FirstName"].ToString(),
                    LastName = row["LastName"].ToString(),
                    BirthDate = Convert.ToDateTime(row["BirthDate"]).ToString("dd/MM/yyyy"),
                    Gender = row["Gender"].ToString(),
                    HireDate = Convert.ToDateTime(row["HireDate"]).ToString("dd/MM/yyyy"),
                    NIT = row["NIT"].ToString(),
                    Address = row["Address"].ToString(),
                    Status = row["Status"].ToString()
                };
            }

            return employee;
        }

       
        public object Update(UpdateEmployee employeeDto)
        {
            (string procedure, List<SqlParameter> parameters) = Queries.Update(employeeDto);

            string[,] tables = new string[,]
            {
                { "Table", "Employee" }
            };

            Object employee = new Object();

            DataSet? ds = _factory.ExecuteProcedure(procedure, parameters, sqlParams, tables);

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                var row = ds.Tables[0].Rows[0];
                employee = new
                {
                    EmployeeID = (int)row["EmployeeID"],
                    DepartmentID = (int)row["DepartmentID"],
                    FirstName = row["FirstName"].ToString(),
                    LastName = row["LastName"].ToString(),
                    BirthDate = Convert.ToDateTime(row["BirthDate"]).ToString("dd/MM/yyyy"),
                    Gender = row["Gender"].ToString(),
                    HireDate = Convert.ToDateTime(row["HireDate"]).ToString("dd/MM/yyyy"),
                    NIT = row["NIT"].ToString(),
                    Address = row["Address"].ToString(),
                    Status = row["Status"].ToString()
                };
            }

            return employee;
        }

        public object GetAll(string? departmentId, string? status, string? startDate, string? endDate)
        {
            (string query, List<SqlParameter> parameters) = Queries.GetAll(departmentId, status, startDate, endDate);

            List<object> employees = new List<object>();

            DataTable? ds = _factory.ExecuteQuery(query, parameters, sqlParams);

            if (ds != null && ds.Rows.Count > 0)
            {
                foreach (DataRow row in ds.Rows)
                {
                    var employee = new
                    {
                        EmployeeID = (int)row["EmployeeID"],
                        FirstName = row["FirstName"].ToString(),
                        LastName = row["LastName"].ToString(),
                        BirthDate = Convert.ToDateTime(row["BirthDate"]).ToString("dd/MM/yyyy"),
                        Gender = row["Gender"].ToString(),
                        HireDate = Convert.ToDateTime(row["HireDate"]).ToString("dd/MM/yyyy"),
                        NIT = row["NIT"].ToString(),
                        DPI = row["DPI"].ToString(),
                        Address = row["Address"].ToString(),
                        Status = row["Status"].ToString(),
                        Age = row["Age"].ToString(),
                        Antiguedad = row["Antiguedad"].ToString(),
                        DepartmentName = row["DepartmentName"].ToString(),
                        DepartmentStatus = row["DepartmentStatus"].ToString(),
                    };
                    employees.Add(employee);
                }
            }

            return employees;
        }

       
        public object GetByID(int employeeId)
        {
            (string procedure, List<SqlParameter> parameters) = Queries.GetById(employeeId);

            string[,] tables = new string[,]
            {
                { "Table", "Employee" }
            };

            Object employee = new Object();

            DataSet? ds = _factory.ExecuteProcedure(procedure, parameters, sqlParams, tables);

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                var row = ds.Tables[0].Rows[0];
                employee = new
                {
                    EmployeeID = (int)row["EmployeeID"],
                    DepartmentID = (int)row["DepartmentID"],
                    FirstName = row["FirstName"].ToString(),
                    LastName = row["LastName"].ToString(),
                    BirthDate = Convert.ToDateTime(row["BirthDate"]).ToString("yyyy-MM-dd"),
                    Gender = row["Gender"].ToString(),
                    HireDate = Convert.ToDateTime(row["HireDate"]).ToString("yyyy-MM-dd"),
                    NIT = row["Nit"].ToString(),
                    DPI = row["DPI"].ToString(),
                    Address = row["Address"].ToString(),
                    Status = row["Status"].ToString()
                };
            }

            return employee;
        }

    }
}
