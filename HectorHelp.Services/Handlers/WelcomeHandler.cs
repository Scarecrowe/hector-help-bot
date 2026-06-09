namespace HectorHelp.Services.Handlers
{
    using HectorHelp.Core.Commands;
    using HectorHelp.Services.Commands;

    public class WelcomeHandler : IHandleCommand<WelcomeCommand>
    {
        public object Handle(WelcomeCommand arg)
        {
            return "Hello, my name is Hector. How can i help you?";
        }
    }
}
