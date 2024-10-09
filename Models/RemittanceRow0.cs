using System;

namespace Harborline.Portal.Models
{
    public class RemittanceRow0
    {
        public DateTime EffectiveDate { get; set; }
        public string SourceFile { get; set; }
        public string Reference { get; set; }
        public string Comment { get; set; }
        public DateTime ReceivedAt { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
