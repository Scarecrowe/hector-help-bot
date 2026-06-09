namespace HectorHelp.Services.Handlers
{
    using HectorHelp.Core.Commands;
    using HectorHelp.Services.Commands;

    public class SocialServicesHandler : IHandleCommand<SocialServicesCommand>
    {
        public object Handle(SocialServicesCommand arg)
        {
            return "We are now putting you in touch with social services<br/><a href='https://online.norfolk.gov.uk/socialcareenquiry/Default.aspx'>Report concern now</a>";
        }
    }
}
