namespace HectorHelp.Core.Commands
{
    public interface IHandleCommand<in T>
        where T : ICommand
    {
        object Handle(T arg);
    }
}
