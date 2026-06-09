namespace HectorHelp.Services.Handlers
{
    using HectorHelp.Core.Commands;
    using HectorHelp.Services.Commands;

    public class NoMatchingHandler : IHandleCommand<NoMatchingCommand>
    {
        public object Handle(NoMatchingCommand arg)
        {
            return "If you give me some more information I can find the best action to take to help you.";
        }
    }
}
