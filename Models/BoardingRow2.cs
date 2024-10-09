using System;

namespace Harborline.Portal.Models
{
    public class BoardingRow2
    {
        public string InvestorCode { get; set; }
        public string LoanNumber { get; set; }
        public string SourceFile { get; set; }
        public string Reference { get; set; }
        public string Comment { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
