using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(WebBanMeoOnline.Startup))]
namespace WebBanMeoOnline
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
