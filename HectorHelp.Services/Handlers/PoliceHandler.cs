namespace HectorHelp.Services.Handlers
{
    using HectorHelp.Core.Commands;
    using HectorHelp.Services.Commands;

    public class PoliceHandler : IHandleCommand<PoliceCommand>
    {
        public object Handle(PoliceCommand arg)
        {
            return "This is a serious nature question, pass to the police";
        }
    }
}
