namespace HectorHelp.Services.Handlers
{
    using HectorHelp.Core.Commands;
    using HectorHelp.Services.Commands;

    using HectorHelp.Core.Extensions;
    using HectorHelp.Domain;

    public class HelpResponseHandler : IHandleCommand<HelpResponseCommand>
    {
        public object Handle(HelpResponseCommand arg)
        {
            if (arg.Words.Matches(No.Words))
            {
                return new MentorPromptCommand();
            }

            if (arg.Words.Matches(ChildLine.Words))
            {
                return new ChildLineCommand();
            }

            if (arg.Words.Matches(YouthMentalHealthTeam.Words))
            {
                return new YouthMentalHealthTeamCommand();
            }

            if (arg.Words.Matches(SocialServices.Words))
            {
                return new SocialServicesCommand();
            }

            return new ProfessionalPromptCommand();
        }
    }
}
