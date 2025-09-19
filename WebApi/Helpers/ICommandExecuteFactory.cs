namespace WebApi.Helpers
{
    public interface ICommandExecuteFactory
    {
        ICommandExecute GetExecutor(string provider);
    }
}
