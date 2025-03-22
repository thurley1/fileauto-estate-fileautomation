using System;
using System.Web.UI;

namespace Harborline.Portal.Controls
{
    public partial class InvestorPicker : UserControl
    {
        public string Caption2 { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Caption2))
            {
                Caption.Text = Caption2;
            }
        }
    }
}
// rev 29
