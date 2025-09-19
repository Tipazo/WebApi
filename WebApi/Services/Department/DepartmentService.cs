using Microsoft.Data.SqlClient;
using System.Data;
using WebApi.DTO;
using WebApi.Helpers;
using WebApi.Models;

namespace WebApi.Services.Department
{
    public class DepartmentService : IDepartment
    {

        private readonly ICommandExecute _factory;
        SqlServerParams sqlParams = new SqlServerParams();

        public DepartmentService(ICommandExecuteFactory factory)
        {
            _factory = factory.GetExecutor(Environment.GetEnvironmentVariable("DB_PROVIDER"));
            sqlParams.port = Int32.Parse(Environment.GetEnvironmentVariable("DB_PORT"));
            sqlParams.host = Environment.GetEnvironmentVariable("DB_HOST");
            sqlParams.user = Environment.GetEnvironmentVariable("DB_USER");
            sqlParams.password = Environment.GetEnvironmentVariable("DB_PASS");
            sqlParams.database = Environment.GetEnvironmentVariable("DB_DATABASE");
        }

        public Object Insert(string name, string status)
        {
            (string procedure, List<SqlParameter> parameters) = Queries.Insert(name, status);

            string[,] tables = new string[,]
            {
                { "Table", "Department" }
            };

            Object departament = new Object();

            DataSet? ds = _factory.ExecuteProcedure(procedure, parameters, sqlParams, tables);

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                var row = ds.Tables[0].Rows[0];
                departament = new
                {
                    DepartmentID = (int)row["DepartmentID"],
                    Name = row["Name"].ToString(),
                    Status = row["Status"].ToString()
                };
            }

            return departament;
        }

        public Object Update(UpdateDepartment departamentDto)
        {
            (string procedure, List<SqlParameter> parameters) = Queries.Update(departamentDto);

            string[,] tables = new string[,]
            {
                { "Table", "Department" }
            };

            Object departament = new Object();

            DataSet? ds = _factory.ExecuteProcedure(procedure, parameters, sqlParams, tables);

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                var row = ds.Tables[0].Rows[0];
                departament = new
                {
                    DepartmentID = (int)row["DepartmentID"],
                    Name = row["Name"].ToString(),
                    Status = row["Status"].ToString()
                };
            }

            return departament;
        }

        public object GetByID(int departamentId)
        {
            (string procedure, List<SqlParameter> parameters) = Queries.GetById(departamentId);

            string[,] tables = new string[,]
            {
                { "Table", "Department" }
            };

            Object departament = new Object();

            DataSet? ds = _factory.ExecuteProcedure(procedure, parameters, sqlParams, tables);

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                var row = ds.Tables[0].Rows[0];
                departament = new
                {
                    DepartmentID = (int)row["DepartmentID"],
                    Name = row["Name"].ToString(),
                    Status = row["Status"].ToString()
                };
            }

            return departament;
        }

        public int DisableEmployeesByDepartment(int departamentId)
        {
            (string procedure, List<SqlParameter> parameters) = Queries.DisableEmployeesByDepartment(departamentId);

            string[,] tables = new string[,]
            {
                { "Table", "InactiveEmployees" }
            };

            int rowsAffected = 1;

            DataSet? ds = _factory.ExecuteProcedure(procedure, parameters, sqlParams, tables);

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                var row = ds.Tables[0].Rows[0];
                rowsAffected = (int)row["InactiveEmployees"];
            }

            return rowsAffected;
        }

        public object GetAll(string? status)
        {
            (string query, List<SqlParameter> parameters) = Queries.GetAll(status);

            List<object> departments = new List<object>();

            DataTable? ds = _factory.ExecuteQuery(query, parameters, sqlParams);

            if (ds != null && ds.Rows.Count > 0)
            {
                foreach (DataRow row in ds.Rows)
                {
                    var department = new
                    {
                        DepartmentID = (int)row["DepartmentID"],
                        Name = row["Name"].ToString(),
                        Status = row["Status"].ToString()
                    };
                    departments.Add(department);
                }
            }

            return departments;
        }

    }
}
