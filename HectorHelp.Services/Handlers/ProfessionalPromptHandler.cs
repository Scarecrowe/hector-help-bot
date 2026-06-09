namespace HectorHelp.Services.Handlers
{
    using HectorHelp.Core.Commands;
    using HectorHelp.Services.Commands;

    public class ProfessionalPromptHandler : IHandleCommand<ProfessionalPromptCommand>
    {
        public object Handle(ProfessionalPromptCommand arg)
        {

            return "Would you like to speak to, Childline, the youth mental health team or Social Services? I feel this is the best action to take.";
        }
    }
}
