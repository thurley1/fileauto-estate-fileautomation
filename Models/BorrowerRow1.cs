using System;

namespace Harborline.Portal.Models
{
    public class BorrowerRow1
    {
        public DateTime EffectiveDate { get; set; }
        public string LoanNumber { get; set; }
        public decimal Amount { get; set; }
        public string Comment { get; set; }
        public string InvestorCode { get; set; }
        public string Status { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
