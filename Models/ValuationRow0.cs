using System;

namespace Harborline.Portal.Models
{
    public class ValuationRow0
    {
        public string Reference { get; set; }
        public string LoanNumber { get; set; }
        public string SourceFile { get; set; }
        public decimal Amount { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
