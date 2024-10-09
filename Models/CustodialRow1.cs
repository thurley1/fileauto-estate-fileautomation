using System;

namespace Harborline.Portal.Models
{
    public class CustodialRow1
    {
        public string InvestorCode { get; set; }
        public DateTime EffectiveDate { get; set; }
        public decimal Amount { get; set; }
        public string SourceFile { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
