using System;

namespace Harborline.Portal.Models
{
    public class DelinquencyRow0
    {
        public string LoanNumber { get; set; }
        public string Comment { get; set; }
        public string Status { get; set; }
        public DateTime ReceivedAt { get; set; }
        public string Reference { get; set; }
        public DateTime EffectiveDate { get; set; }
        public decimal Amount { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
// rev 129
