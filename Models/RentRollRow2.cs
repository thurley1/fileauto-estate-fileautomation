using System;

namespace Harborline.Portal.Models
{
    public class RentRollRow2
    {
        public string InvestorCode { get; set; }
        public DateTime ReceivedAt { get; set; }
        public string Reference { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string Comment { get; set; }
        public string Status { get; set; }
        public decimal Amount { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
