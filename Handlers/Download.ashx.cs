using System.Web;

namespace Harborline.Portal.Handlers
{
    public class DownloadHandler : IHttpHandler
    {
        public bool IsReusable
        {
            get { return false; }
        }

        public void ProcessRequest(HttpContext context)
        {
            var id = context.Request.QueryString["id"];
            if (string.IsNullOrEmpty(id))
            {
                context.Response.StatusCode = 400;
                return;
            }

            context.Response.ContentType = "text/plain";
            context.Response.Write(id);
        }
    }
}
// rev 16
