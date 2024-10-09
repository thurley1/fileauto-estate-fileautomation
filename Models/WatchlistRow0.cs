using System;

namespace Harborline.Portal.Models
{
    public class WatchlistRow0
    {
        public decimal Amount { get; set; }
        public string InvestorCode { get; set; }
        public string Reference { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime ReceivedAt { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
