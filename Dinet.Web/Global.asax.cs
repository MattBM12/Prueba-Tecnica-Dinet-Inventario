using System;
using System.Globalization;
using System.Threading;
using System.Web.Mvc;
using System.Web.Routing;

namespace Dinet.Web
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            // Forzar cultura es-PE en cada request
            CultureInfo peruCulture = new CultureInfo("es-PE");
            Thread.CurrentThread.CurrentCulture = peruCulture;
            Thread.CurrentThread.CurrentUICulture = peruCulture;
        }
    }
}
