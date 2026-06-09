namespace HectorHelp.Services.Handlers
{
    using HectorHelp.Core.Commands;
    using HectorHelp.Services.Commands;

    public class MentorPromptHandler : IHandleCommand<MentorPromptCommand>
    {
        public object Handle(MentorPromptCommand arg)
        {
            return "Would you like us to put you in touch with a personal mentor?";
        }
    }
}
