using System;

namespace Harborline.Portal.Models
{
    public class CollateralRow2
    {
        public DateTime EffectiveDate { get; set; }
        public string Comment { get; set; }
        public string Status { get; set; }
        public string InvestorCode { get; set; }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}
