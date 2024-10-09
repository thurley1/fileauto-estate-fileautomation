using System;

namespace Harborline.Portal.Models
{
    public class RemittanceRow2
    {
        public string InvestorCode { get; set; }
        public DateTime EffectiveDate { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string Comment { get; set; }
        public string Reference { get; set; }
        public string LoanNumber { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
