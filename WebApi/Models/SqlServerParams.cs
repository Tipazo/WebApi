namespace WebApi.Models
{
    public class SqlServerParams
    {
        public string host { get; set; } = "localhost";
        public int port { get; set; } = 1433;
        public string? database { get; set; } = null;
        public string? user { get; set; } = null;
        public string? password { get; set; } = null;
        
        public string GetConnectionString()
        {
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

            if (environment == "Development")
            {
                return $"Server={host},{port};Database={database};User Id={user};Password={password};Encrypt=true;TrustServerCertificate=true;";
            } else
            {
                return $"Server=tcp:{host},{port};Initial Catalog={database};Persist Security Info=False;User ID={user};Password={password};MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
            }
        }
    }
}
