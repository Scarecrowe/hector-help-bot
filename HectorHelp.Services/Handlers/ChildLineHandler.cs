namespace HectorHelp.Services.Handlers
{
    using HectorHelp.Core.Commands;
    using HectorHelp.Services.Commands;

    public class ChildLineHandler : IHandleCommand<ChildLineCommand>
    {
        public object Handle(ChildLineCommand arg)
        {
            return "We are now contacting child line on your behalf.";
        }
    }
}
