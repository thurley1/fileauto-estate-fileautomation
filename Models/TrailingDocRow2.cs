using System;

namespace Harborline.Portal.Models
{
    public class TrailingDocRow2
    {
        public string Comment { get; set; }
        public DateTime ReceivedAt { get; set; }
        public string SourceFile { get; set; }
        public decimal Amount { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string Reference { get; set; }
        public string Status { get; set; }
        public string InvestorCode { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
