using System;

namespace Harborline.Portal.Models
{
    public class DelinquencyRow1
    {
        public DateTime ReceivedAt { get; set; }
        public string SourceFile { get; set; }
        public string Comment { get; set; }
        public decimal Amount { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
