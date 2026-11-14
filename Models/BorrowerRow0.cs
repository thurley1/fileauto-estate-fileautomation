using System;

namespace Harborline.Portal.Models
{
    public class BorrowerRow0
    {
        public string InvestorCode { get; set; }
        public string SourceFile { get; set; }
        public string Comment { get; set; }
        public decimal Amount { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
// rev 129
