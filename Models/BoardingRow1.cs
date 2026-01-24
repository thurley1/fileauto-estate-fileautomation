using System;

namespace Harborline.Portal.Models
{
    public class BoardingRow1
    {
        public string Reference { get; set; }
        public string Comment { get; set; }
        public decimal Amount { get; set; }
        public DateTime ReceivedAt { get; set; }
        public string LoanNumber { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string Status { get; set; }
        public string InvestorCode { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
// rev 80
