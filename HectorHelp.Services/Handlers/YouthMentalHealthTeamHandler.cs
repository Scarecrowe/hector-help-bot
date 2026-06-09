namespace HectorHelp.Services.Handlers
{
    using HectorHelp.Core.Commands;
    using HectorHelp.Services.Commands;

    public class ForumHandler : IHandleCommand<ForumCommand>
    {
        public object Handle(ForumCommand arg)
        {
            return "Inform user about the forum or supply a link / maybe redirect??";
        }
    }
}
