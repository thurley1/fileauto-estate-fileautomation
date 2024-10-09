using System;

namespace Harborline.Portal.Models
{
    public class InvestorRow0
    {
        public string Status { get; set; }
        public string LoanNumber { get; set; }
        public string InvestorCode { get; set; }
        public decimal Amount { get; set; }
        public string Comment { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
