namespace HectorHelp.Services.Commands
{
    using HectorHelp.Core.Commands;

    using Microsoft.Bot.Connector;

    public class ProfessionalResponseCommand : ICommand
    {
        public Activity Activity { get; set; }

        public string[] Words { get; set; }
    }
}
