using System;

namespace Harborline.Portal.Models
{
    public class AppraisalRow0
    {
        public string Status { get; set; }
        public string LoanNumber { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string SourceFile { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
// rev 69
