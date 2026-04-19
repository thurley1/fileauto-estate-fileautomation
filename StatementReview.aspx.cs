using System;
using System.Web.UI;
using Harborline.Portal.Business;

namespace Harborline.Portal
{
    public partial class StatementReview : Page
    {
        private readonly StatementService _service = new StatementService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            StatusFilter.DataSource = _service.StatusCodes();
            StatusFilter.DataBind();
        }

        protected void Search_Click(object sender, EventArgs e)
        {
            var loanNumber = (LoanNumber.Text ?? string.Empty).Trim();
            if (loanNumber.Length == 0)
            {
                Status.Text = "Enter a loan number.";
                return;
            }

            var rows = _service.Find(loanNumber, StatusFilter.SelectedValue);
            if (rows == 0)
            {
                Status.Text = "No rows matched.";
            }
            else
            {
                StatementReviewGrid.DataBind();
                Status.Text = rows + " row(s)";
            }
        }
    }
}
// rev 95
