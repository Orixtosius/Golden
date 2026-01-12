namespace BuildingBlock.Application;

public interface ICommandHandler<in TCommand, TResult>
{
    public Task<TResult> Handle(TCommand command, CancellationToken cancellationToken);
}
