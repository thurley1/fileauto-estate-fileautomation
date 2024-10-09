using System.Web.Services;

namespace Harborline.Portal.Services
{
    [WebService(Namespace = "http://harborline.local/services/")]
    public class RemittanceFeed : WebService
    {
        [WebMethod]
        public string Ping()
        {
            return "ok";
        }

        [WebMethod]
        public int Count(string loanNumber)
        {
            return string.IsNullOrWhiteSpace(loanNumber) ? 0 : loanNumber.Trim().Length;
        }
    }
}
