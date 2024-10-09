using System;

namespace Harborline.Portal.Models
{
    public class LoanTapeRow2
    {
        public string Comment { get; set; }
        public string InvestorCode { get; set; }
        public decimal Amount { get; set; }
        public string SourceFile { get; set; }
        public string Status { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime ReceivedAt { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
