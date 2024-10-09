using System;

namespace Harborline.Portal.Models
{
    public class DisbursementRow2
    {
        public string SourceFile { get; set; }
        public string LoanNumber { get; set; }
        public DateTime EffectiveDate { get; set; }
        public decimal Amount { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
