namespace HectorHelp.Services.Handlers
{
    using HectorHelp.Core.Commands;
    using HectorHelp.Services.Commands;

    public class YouthMentalHealthTeamHandler : IHandleCommand<YouthMentalHealthTeamCommand>
    {
        public object Handle(YouthMentalHealthTeamCommand arg)
        {
            return "We are now putting you in touch with a youth mental health worker";
        }
    }
}
