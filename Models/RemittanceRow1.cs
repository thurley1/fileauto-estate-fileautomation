using System;

namespace Harborline.Portal.Models
{
    public class RemittanceRow1
    {
        public string InvestorCode { get; set; }
        public decimal Amount { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string LoanNumber { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
// rev 52
