namespace HectorHelp.Services.Handlers
{
    using HectorHelp.Core.Commands;
    using HectorHelp.Services.Commands;

    public class HelpPromptHandler : IHandleCommand<HelpPromptCommand>
    {
        public object Handle(HelpPromptCommand arg)
        {
            return "Would you liek us to refer you or do you feel comfortable doing this yourself?";
        }
    }
}
