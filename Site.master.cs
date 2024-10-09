using System;

namespace Harborline.Portal
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                UserName.Text = Context.User == null ? "guest" : Context.User.Identity.Name;
                FooterText.Text = "Build " + DateTime.UtcNow.ToString("yyyyMMdd");
            }
        }

        protected void SignOut_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("~/Default.aspx");
        }
    }
}
