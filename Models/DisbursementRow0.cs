using System;

namespace Harborline.Portal.Models
{
    public class DisbursementRow0
    {
        public string SourceFile { get; set; }
        public string Reference { get; set; }
        public DateTime ReceivedAt { get; set; }
        public string Status { get; set; }
        public string Comment { get; set; }
        public DateTime EffectiveDate { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
