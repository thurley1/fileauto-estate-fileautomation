using System;

namespace Harborline.Portal.Models
{
    public class BankFileRow2
    {
        public decimal Amount { get; set; }
        public string InvestorCode { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime ReceivedAt { get; set; }
        public string LoanNumber { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
// rev 13
