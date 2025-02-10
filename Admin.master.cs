using System;

namespace Harborline.Portal
{
    public partial class Admin : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Context.User == null || !Context.User.IsInRole("Administrators"))
            {
                Response.Redirect("~/Default.aspx");
            }
        }
    }
}
// rev 22
