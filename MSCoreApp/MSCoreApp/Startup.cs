using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(MSCoreApp.Startup))]
namespace MSCoreApp
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
