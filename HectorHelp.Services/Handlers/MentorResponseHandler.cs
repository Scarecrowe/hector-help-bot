namespace HectorHelp.Services.Handlers
{
    using HectorHelp.Core.Commands;
    using HectorHelp.Services.Commands;

    using HectorHelp.Core.Extensions;
    using HectorHelp.Domain;

    public class MentorResponseHandler : IHandleCommand<MentorResponseCommand>
    {
        public object Handle(MentorResponseCommand arg)
        {
            if (arg.Words.Matches(No.Words))
            {
                return new ProfessionalPromptCommand();
            }

            return new MentorNotifyCommand();
        }
    }
}
