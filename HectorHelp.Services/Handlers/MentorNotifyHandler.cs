namespace HectorHelp.Services.Handlers
{
    using HectorHelp.Core.Commands;
    using HectorHelp.Services.Commands;

    public class MentorNotifyHandler : IHandleCommand<MentorNotifyCommand>
    {
        public object Handle(MentorNotifyCommand arg)
        {
            return "Setting you up now with a mentor -> would open a chat to the live mentor...";
        }
    }
}
