using System;

namespace Harborline.Portal.Models
{
    public class LoanTapeRow0
    {
        public string LoanNumber { get; set; }
        public string Reference { get; set; }
        public string SourceFile { get; set; }
        public string InvestorCode { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
