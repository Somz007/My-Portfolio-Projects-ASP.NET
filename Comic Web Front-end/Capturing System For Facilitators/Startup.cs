using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(SLD521_FA1_10242.Startup))]
namespace SLD521_FA1_10242
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
