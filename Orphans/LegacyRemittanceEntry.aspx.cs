using System;
using System.Web.UI;

namespace Harborline.Portal
{
    /// <summary>
    /// The markup for this page is no longer in the repository. Left in place because nobody
    /// could establish whether anything still linked to it.
    /// </summary>
    public partial class LegacyRemittanceEntry : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("~/RemittanceReview.aspx");
        }
    }
}
