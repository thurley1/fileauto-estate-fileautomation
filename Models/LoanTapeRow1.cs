using System;

namespace Harborline.Portal.Models
{
    public class LoanTapeRow1
    {
        public string LoanNumber { get; set; }
        public string SourceFile { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime ReceivedAt { get; set; }
        public string Status { get; set; }
        public string Reference { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
