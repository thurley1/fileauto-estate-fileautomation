using System;

namespace Harborline.Portal.Models
{
    public class InvestorRow1
    {
        public decimal Amount { get; set; }
        public string InvestorCode { get; set; }
        public string SourceFile { get; set; }
        public string Status { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
