using System;
using System.Web;

namespace Harborline.Portal
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            var error = Server.GetLastError();
            if (error != null)
            {
                System.Diagnostics.Trace.WriteLine(error.Message);
            }
        }
    }
}
