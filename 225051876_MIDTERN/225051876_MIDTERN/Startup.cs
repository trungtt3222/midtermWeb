using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(_225051876_MIDTERN.Startup))]
namespace _225051876_MIDTERN
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
