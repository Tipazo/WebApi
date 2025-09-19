using Microsoft.Data.SqlClient;
using System.Data;
using WebApi.Models;

namespace WebApi.Helpers
{
    public interface ICommandExecute
    {
        public DataTable? ExecuteQuery(string query, List<SqlParameter> parameters, SqlServerParams sqlParams);

        public DataSet? ExecuteProcedure(string procedure, List<SqlParameter> parameters, SqlServerParams sqlParams, string[,] tables);
    }
}
