namespace Command.Service.Service;

public interface ICommandService
{
    Task ExecuteAsync(CancellationToken cancellationToken = default);
    
    void Start(CancellationToken cancellationToken = default);
}