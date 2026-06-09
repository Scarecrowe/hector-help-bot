namespace HectorHelp.Bot
{
    using System.Web.Http;

    using HectorHelp.Bot;

    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }
    }
}
