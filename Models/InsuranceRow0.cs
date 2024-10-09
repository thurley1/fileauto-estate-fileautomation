using System;

namespace Harborline.Portal.Models
{
    public class InsuranceRow0
    {
        public string Status { get; set; }
        public string LoanNumber { get; set; }
        public decimal Amount { get; set; }
        public string SourceFile { get; set; }
        public string InvestorCode { get; set; }
        public DateTime EffectiveDate { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
