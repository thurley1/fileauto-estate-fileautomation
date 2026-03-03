using System;

namespace Harborline.Portal.Models
{
    public class CovenantRow1
    {
        public decimal Amount { get; set; }
        public string SourceFile { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime ReceivedAt { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
// rev 88
