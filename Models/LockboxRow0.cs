using System;

namespace Harborline.Portal.Models
{
    public class LockboxRow0
    {
        public string Reference { get; set; }
        public string Comment { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime ReceivedAt { get; set; }
        public string SourceFile { get; set; }
        public string Status { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
