using WebApi.Helpers;

namespace WebApi.Helpers
{
    public class CommandExecuteFactory : ICommandExecuteFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public CommandExecuteFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public ICommandExecute GetExecutor(string provider)
        {
            return provider switch
            {
                "SqlServer" => _serviceProvider.GetRequiredService<SqlServerHelper>(),
                _ => throw new NotSupportedException($"Proveedor '{provider}' no soportado")
            };
        }
    }
}